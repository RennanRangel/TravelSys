document.addEventListener("DOMContentLoaded", () => {
  const modal = document.getElementById("addCardModal");
  const form = document.getElementById("hotelPaymentForm");
  const paymentType = document.getElementById("selectedPaymentType");
  const dueNow = document.getElementById("hotelPaymentDueNow");
  const submitButton = document.querySelector(".hotel-confirm-button");

  const openModal = () => {
    if (!modal) return;
    modal.classList.add("is-open");
    modal.setAttribute("aria-hidden", "false");
    document.body.style.overflow = "hidden";
    modal.querySelector('input[name="cardNumber"]')?.focus();
  };
  const closeModal = () => {
    if (!modal) return;
    modal.classList.remove("is-open");
    modal.setAttribute("aria-hidden", "true");
    document.body.style.removeProperty("overflow");
  };

  document.querySelector("[data-open-card-modal]")?.addEventListener("click", openModal);
  document.querySelector("[data-close-card-modal]")?.addEventListener("click", closeModal);
  modal?.addEventListener("click", (event) => {
    if (event.target === modal) closeModal();
  });
  document.addEventListener("keydown", (event) => {
    if (event.key === "Escape") closeModal();
  });

  document.querySelectorAll('.hotel-payment-plan input[name="paymentPlanChoice"]').forEach((radio) => {
    radio.addEventListener("change", () => {
      document.querySelectorAll(".hotel-payment-plan").forEach((plan) => plan.classList.remove("is-selected"));
      radio.closest(".hotel-payment-plan")?.classList.add("is-selected");
      if (paymentType) paymentType.value = radio.value;
      const amount = radio.value === "part" ? radio.closest(".hotel-payment-plan")?.querySelector(".hotel-plan-amount")?.textContent : document.querySelector('.hotel-payment-plan input[value="full"]')?.closest(".hotel-payment-plan")?.querySelector(".hotel-plan-amount")?.textContent;
      if (dueNow && amount) dueNow.textContent = amount;
    });
  });

  document.querySelectorAll('.hotel-saved-card input[name="selectedCardId"]').forEach((radio) => {
    radio.addEventListener("change", () => {
      document.querySelectorAll(".hotel-saved-card").forEach((card) => card.classList.remove("is-selected"));
      radio.closest(".hotel-saved-card")?.classList.add("is-selected");
    });
  });

  form?.addEventListener("submit", (event) => {
    if (!form.querySelector('input[name="selectedCardId"]:checked')) {
      event.preventDefault();
      return;
    }
    if (submitButton) {
      submitButton.disabled = true;
      submitButton.classList.add("is-loading");
      submitButton.innerHTML = 'Processando reserva <i class="fas fa-spinner fa-spin" aria-hidden="true"></i>';
    }
  });
});
