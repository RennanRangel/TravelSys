namespace ProjetoHotelAviao.Services;

public sealed record SavedImagesResult(List<string> RelativePaths, string? Error)
{
    public bool Success => Error == null;
}

public static class ImageUploadValidator
{
    public const long MaxFileSize = 5 * 1024 * 1024;

    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".webp"
    };

    /// <summary>
    /// Valida extensão permitida, assinatura (magic bytes) compatível com a extensão e
    /// tamanho máximo de 5 MB. Retorna a extensão canônica derivada do tipo detectado.
    /// </summary>
    public static bool TryValidateImage(IFormFile file, out string canonicalExt, out string? error)
    {
        canonicalExt = string.Empty;
        error = null;

        if (file == null || file.Length <= 0)
        {
            error = "O arquivo está vazio.";
            return false;
        }

        if (file.Length > MaxFileSize)
        {
            error = "O arquivo excede o limite de 5 MB.";
            return false;
        }

        var extension = Path.GetExtension(file.FileName ?? string.Empty)?.ToLowerInvariant() ?? string.Empty;
        if (!AllowedExtensions.Contains(extension))
        {
            error = "Extensão não permitida. Use .jpg, .jpeg, .png ou .webp.";
            return false;
        }

        var header = new byte[12];
        int read;
        using (var stream = file.OpenReadStream())
        {
            if (stream.CanSeek) stream.Position = 0;
            read = 0;
            while (read < header.Length)
            {
                var n = stream.Read(header, read, header.Length - read);
                if (n == 0) break;
                read += n;
            }
            if (stream.CanSeek) stream.Position = 0;
        }

        var detected = DetectType(header, read);
        if (detected == null)
        {
            error = "Conteúdo do arquivo não é uma imagem JPG, PNG ou WebP válida.";
            return false;
        }

        var expected = extension switch
        {
            ".jpg" or ".jpeg" => "jpg",
            ".png" => "png",
            ".webp" => "webp",
            _ => null
        };

        if (!string.Equals(detected, expected, StringComparison.Ordinal))
        {
            error = "A extensão do arquivo não corresponde ao conteúdo da imagem.";
            return false;
        }

        canonicalExt = detected switch
        {
            "jpg" => ".jpg",
            "png" => ".png",
            "webp" => ".webp",
            _ => string.Empty
        };
        return true;
    }

    /// <summary>
    /// Grava todos os arquivos já validados com nome GUID + extensão canônica.
    /// Em caso de falha, remove (best-effort) tudo o que já foi criado neste request.
    /// </summary>
    public static async Task<SavedImagesResult> SaveValidatedImagesAsync(
        IReadOnlyList<(IFormFile File, string CanonicalExt)> files,
        string uploadsPath)
    {
        var created = new List<string>();
        try
        {
            if (files.Count > 0)
            {
                Directory.CreateDirectory(uploadsPath);
            }

            foreach (var (file, canonicalExt) in files)
            {
                var fileName = Guid.NewGuid().ToString("N") + canonicalExt;
                var fullPath = Path.Combine(uploadsPath, fileName);

                using (var input = file.OpenReadStream())
                {
                    if (input.CanSeek) input.Position = 0;
                    using var output = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                    created.Add(fullPath);

                    var buffer = new byte[81920];
                    long total = 0;
                    int read;
                    while ((read = await input.ReadAsync(buffer.AsMemory(0, buffer.Length))) > 0)
                    {
                        total += read;
                        if (total > MaxFileSize)
                        {
                            throw new InvalidOperationException("O arquivo excede o limite de 5 MB.");
                        }
                        await output.WriteAsync(buffer.AsMemory(0, read));
                    }

                    if (total == 0)
                    {
                        throw new InvalidOperationException("O arquivo está vazio.");
                    }
                }
            }

            var relativePaths = created
                .Select(p => "/images/uploads/" + Path.GetFileName(p))
                .ToList();
            return new SavedImagesResult(relativePaths, null);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            DeleteFilesByFullPath(created);
            return new SavedImagesResult(new List<string>(), "Não foi possível salvar a imagem: " + ex.Message);
        }
    }

    /// <summary>
    /// Remove arquivos previamente gravados neste request (best-effort, apenas dentro da pasta de uploads).
    /// </summary>
    public static void DeleteUploadedImages(IEnumerable<string> relativePaths, string uploadsPath)
    {
        foreach (var relativePath in relativePaths)
        {
            try
            {
                var fileName = Path.GetFileName(relativePath);
                if (string.IsNullOrEmpty(fileName)) continue;
                var fullPath = Path.Combine(uploadsPath, fileName);
                if (File.Exists(fullPath)) File.Delete(fullPath);
            }
            catch
            {
                // best-effort
            }
        }
    }

    private static void DeleteFilesByFullPath(IEnumerable<string> fullPaths)
    {
        foreach (var fullPath in fullPaths)
        {
            try
            {
                if (File.Exists(fullPath)) File.Delete(fullPath);
            }
            catch
            {
                // best-effort
            }
        }
    }

    private static string? DetectType(byte[] header, int length)
    {
        if (length >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF)
        {
            return "jpg";
        }

        if (length >= 8 &&
            header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47 &&
            header[4] == 0x0D && header[5] == 0x0A && header[6] == 0x1A && header[7] == 0x0A)
        {
            return "png";
        }

        if (length >= 12 &&
            header[0] == 'R' && header[1] == 'I' && header[2] == 'F' && header[3] == 'F' &&
            header[8] == 'W' && header[9] == 'E' && header[10] == 'B' && header[11] == 'P')
        {
            return "webp";
        }

        return null;
    }
}
