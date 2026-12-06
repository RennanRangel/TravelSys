document.addEventListener("DOMContentLoaded", () => {
  syncBookingSummaryFromQuery();
  const DOM = {
    favoriteBtn: document.querySelector(".btn-icon.favorite"),
    shareBtn: document.querySelector(".btn-icon.share"),
  };

  DOM.favoriteBtn?.addEventListener("click", () => {
    const icon = DOM.favoriteBtn.querySelector("i");
    if (icon) {
      const isSaved = icon.classList.contains("fas");
      icon.classList.toggle("fas", !isSaved);
      icon.classList.toggle("far", isSaved);
      icon.style.color = isSaved ? "" : "#ff385c";
    }
  });

  DOM.shareBtn?.addEventListener("click", () => {
    if (navigator.share) {
      navigator
        .share({
          title: document.title,
          url: window.location.href,
        })
        .catch(() => {});
    } else {
      navigator.clipboard.writeText(window.location.href).then(() => {
        alert("Link do voo copiado para a área de transferência!");
      });
    }
  });
});

function syncBookingSummaryFromQuery() {
  const params = new URLSearchParams(window.location.search);
  const departure = params.get("departureDate");
  const returning = params.get("returnDate");
  const adults = parseCount(params.get("adults"), 1);
  const children = parseCount(params.get("children"), 0);
  const infants = parseCount(params.get("infants"), 0);
  const pets = parseCount(params.get("pets"), 0);

  const departureLabel = document.getElementById("bookingDepartureDate");
  const returnLabel = document.getElementById("bookingReturnDate");
  const passengerLabel = document.getElementById("bookingPassengers");
  const departureInput = document.getElementById("bookingDepartureDateInput");
  const returnInput = document.getElementById("bookingReturnDateInput");
  const adultsInput = document.getElementById("bookingAdultsInput");
  const childrenInput = document.getElementById("bookingChildrenInput");
  const infantsInput = document.getElementById("bookingInfantsInput");
  const petsInput = document.getElementById("bookingPetsInput");

  if (departureLabel && params.has("departureDate")) {
    departureLabel.textContent = formatQueryDate(departure) || "Data não selecionada";
  }
  if (returnLabel && params.has("returnDate")) {
    returnLabel.textContent = formatQueryDate(returning) || "Data não selecionada";
  }
  if (passengerLabel && (params.has("adults") || params.has("children") || params.has("infants"))) {
    const parts = [`${adults} ${adults === 1 ? "adulto" : "adultos"}`];
    if (children > 0) parts.push(`${children} ${children === 1 ? "criança" : "crianças"}`);
    if (infants > 0) parts.push(`${infants} ${infants === 1 ? "bebê" : "bebês"}`);
    if (pets > 0) parts.push(`${pets} ${pets === 1 ? "animal" : "animais"}`);
    passengerLabel.textContent = parts.join(", ");
  }

  if (departureInput && params.has("departureDate")) departureInput.value = departure || "";
  if (returnInput && params.has("returnDate")) returnInput.value = returning || "";
  if (adultsInput && params.has("adults")) adultsInput.value = String(adults);
  if (childrenInput && params.has("children")) childrenInput.value = String(children);
  if (infantsInput && params.has("infants")) infantsInput.value = String(infants);
  if (petsInput && params.has("pets")) petsInput.value = String(pets);
}

function parseCount(value, fallback) {
  const parsed = Number.parseInt(value, 10);
  return Number.isFinite(parsed) && parsed >= 0 ? parsed : fallback;
}

function formatQueryDate(value) {
  const match = /^(\d{4})-(\d{2})-(\d{2})$/.exec(value || "");
  if (!match) return "";
  const [, year, month, day] = match;
  return `${day}/${month}/${year}`;
}

function updateFlightPrice(baseVal, name, className, multiplier, travelerCount) {
  const priceDisplay = document.getElementById("flight-price-display");
  const titleDisplay = document.getElementById("features-title-display");
  const classInput = document.getElementById("flightClassInput");

  const finalPrice = parseFloat(baseVal) * (multiplier || 1) * (travelerCount || 1);

  if (priceDisplay) {
    priceDisplay.innerHTML = finalPrice.toLocaleString("pt-BR", {
        minimumFractionDigits: 2,
        maximumFractionDigits: 2,
      });
  }
  if (titleDisplay) {
    titleDisplay.innerHTML = name;
  }
  if (classInput) {
    classInput.value = className;
  }
}
