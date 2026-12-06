document.addEventListener("DOMContentLoaded", () => {
  const checkIn = document.getElementById("hotelBookingCheckIn");
  const checkOut = document.getElementById("hotelBookingCheckOut");
  const guests = document.querySelector('.hotel-stay-form input[name="guests"]');
  const priceBox = document.querySelector(".hotel-booking-page .booking-price-breakdown");
  if (!checkIn || !checkOut || !guests || !priceBox) return;

  const pricePerNight = Number(priceBox.dataset.pricePerNight || 0);
  const serviceFee = Number(priceBox.dataset.serviceFee || 0);
  const today = new Date();
  today.setHours(0, 0, 0, 0);
  const isoDate = (date) => {
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, "0");
    const day = String(date.getDate()).padStart(2, "0");
    return `${year}-${month}-${day}`;
  };
  const parseDate = (value) => {
    if (!value) return null;
    const [year, month, day] = value.split("-").map(Number);
    return new Date(year, month - 1, day);
  };
  const formatDate = (value) => {
    const date = parseDate(value);
    return date ? new Intl.DateTimeFormat("pt-BR").format(date) : "Selecione a data";
  };
  const currency = (value) => `R$ ${value.toLocaleString("pt-BR", { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`;

  const updateStay = () => {
    const start = parseDate(checkIn.value);
    const end = parseDate(checkOut.value);
    const nights = start && end && end > start ? Math.round((end - start) / 86400000) : 1;
    const baseFare = pricePerNight * nights;
    const taxes = baseFare * 0.1;
    const total = baseFare + taxes + serviceFee;
    const guestCount = Math.max(1, Number(guests.value) || 1);

    document.getElementById("hotelSummaryCheckIn").textContent = formatDate(checkIn.value);
    document.getElementById("hotelSummaryCheckOut").textContent = formatDate(checkOut.value);
    document.getElementById("hotelSummaryGuests").textContent = `${guestCount} ${guestCount === 1 ? "hóspede" : "hóspedes"}`;
    document.getElementById("hotelSummaryNights").textContent = `${nights} ${nights === 1 ? "noite" : "noites"}`;
    document.getElementById("hotelPriceNights").textContent = String(nights);
    document.getElementById("hotelBaseFare").textContent = currency(baseFare);
    document.getElementById("hotelTaxes").textContent = currency(taxes);
    document.getElementById("hotelServiceFee").textContent = currency(serviceFee);
    document.getElementById("hotelTotalPrice").textContent = currency(total);
  };

  const updateCheckoutMinimum = () => {
    const earliest = checkIn.value ? parseDate(checkIn.value) : today;
    earliest.setDate(earliest.getDate() + 1);
    checkOut.min = isoDate(earliest);
    if (checkOut.value && checkOut.value < checkOut.min) checkOut.value = "";
    updateStay();
  };

  checkIn.addEventListener("change", updateCheckoutMinimum);
  checkOut.addEventListener("change", updateStay);
  guests.addEventListener("input", updateStay);
  updateCheckoutMinimum();
});
