document.addEventListener("DOMContentLoaded", () => {
  const shareButton = document.querySelector("[data-share-reservation]");
  const printButton = document.querySelector("[data-print-reservation]");
  const hotelName = document.querySelector(".hotel-ticket-header h1")?.textContent?.trim() || "minha hospedagem";

  shareButton?.addEventListener("click", async () => {
    const shareData = {
      title: `Reserva de hospedagem - ${hotelName}`,
      text: `Confira minha reserva em ${hotelName}.`,
      url: window.location.href,
    };

    try {
      if (navigator.share) await navigator.share(shareData);
      else {
        await navigator.clipboard.writeText(window.location.href);
        shareButton.setAttribute("aria-label", "Link da reserva copiado");
      }
    } catch (error) {
      if (error.name !== "AbortError") console.error("Não foi possível compartilhar a reserva.", error);
    }
  });

  printButton?.addEventListener("click", () => window.print());
});
