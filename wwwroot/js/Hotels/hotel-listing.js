document.addEventListener("DOMContentLoaded", () => {
  const DOM = {
    filterHeaders: document.querySelectorAll(".filter-header"),
    sortTabs: document.querySelectorAll(".sort-tab"),
    favoriteBtns: document.querySelectorAll(".btn-favorite"),
    priceSliders: document.querySelectorAll(".price-range .range-slider"),
    priceLabels: document.querySelectorAll(".price-labels span"),
    newsletterForm: document.querySelector(".newsletter-form"),
    searchBtn: document.querySelector(".btn-search"),
    hotelCardsContainer: document.querySelector(".hotel-cards"),
    resultsInfo: document.querySelector(".results-info p"),
  };

  DOM.filterHeaders.forEach((header) => {
    header.addEventListener("click", function () {
      const icon = this.querySelector("i");
      const content = this.nextElementSibling;
      if (!content || !icon) return;

      const isHidden = content.style.display === "none";
      content.style.display = isHidden ? "block" : "none";
      icon.classList.toggle("fa-chevron-up", isHidden);
      icon.classList.toggle("fa-chevron-down", !isHidden);
    });
  });

  DOM.sortTabs.forEach((tab) => {
    tab.addEventListener("click", () => {
      DOM.sortTabs.forEach((t) => t.classList.remove("active"));
      tab.classList.add("active");
    });
  });

  DOM.hotelCardsContainer?.addEventListener("click", (e) => {
    const btn = e.target.closest(".btn-favorite");
    if (btn) {
      const icon = btn.querySelector("i");
      if (icon) {
        icon.classList.toggle("fas");
        icon.classList.toggle("far");
      }
    }
  });

  if (DOM.priceSliders.length === 2) {
    const [minSlider, maxSlider] = DOM.priceSliders;
    const [minLabel, maxLabel] = DOM.priceLabels;

    minSlider.addEventListener("input", () => {
      const min = parseInt(minSlider.value);
      const max = parseInt(maxSlider.value);
      if (min > max) {
        minSlider.value = max;
        minLabel.textContent = `$${max}`;
      } else {
        minLabel.textContent = `$${min}`;
      }
    });

    maxSlider.addEventListener("input", () => {
      const min = parseInt(minSlider.value);
      const max = parseInt(maxSlider.value);
      if (max < min) {
        maxSlider.value = min;
        maxLabel.textContent = `$${min}`;
      } else {
        maxLabel.textContent = `$${max}`;
      }
    });
  }

  DOM.newsletterForm?.addEventListener("submit", (e) => {
    e.preventDefault();
    const email = DOM.newsletterForm.querySelector(
      'input[type="email"]',
    )?.value;
    if (email) {
      alert("Obrigado por se inscrever!");
      DOM.newsletterForm.reset();
    }
  });

  DOM.searchBtn?.addEventListener("click", (e) => {
    e.preventDefault();
  });
});

function applyPropertyType(type) {
  const propertyTypeInput = document.getElementById("propertyTypeInput");
  const filterForm = document.getElementById("filterForm");
  if (propertyTypeInput && filterForm) {
    var current = propertyTypeInput.value;
    if (current === type) {
      propertyTypeInput.value = "";
    } else {
      propertyTypeInput.value = type;
    }
    filterForm.submit();
  }
}

document.addEventListener("DOMContentLoaded", () => {
  document.querySelectorAll(".hotel-listing-track, .flight-cards-list").forEach((track) => {
    track.addEventListener("click", (event) => {
      const favorite = event.target.closest(".hotel-listing-favorite");
      if (!favorite) return;
      event.preventDefault();
      const icon = favorite.querySelector("i");
      favorite.classList.toggle("is-favorite");
      icon?.classList.toggle("far");
      icon?.classList.toggle("fas");
    });
  });

  document.querySelectorAll("[data-hotel-carousel]").forEach((button) => {
    button.addEventListener("click", () => {
      const track = document.getElementById(button.dataset.hotelCarousel);
      if (!track) return;
      const direction = Number(button.dataset.direction) || 1;
      track.scrollBy({ left: direction * track.clientWidth * 0.8, behavior: "smooth" });
    });
  });

  const searchRow = document.getElementById("hotelListingSearchRow");
  const searchForm = document.getElementById("hotelListingSearchForm");
  const dateField = searchRow?.querySelector(".search-date-field");
  const guestsField = searchRow?.querySelector(".search-passenger-field");
  const datesPicker = document.getElementById("hotelDatesPicker");
  const guestsPicker = document.getElementById("hotelGuestsPicker");
  const datesDisplay = document.getElementById("hotelDatesDisplay");
  const guestsDisplay = document.getElementById("hotelGuestsDisplay");
  const checkInInput = document.getElementById("hotelCheckIn");
  const checkOutInput = document.getElementById("hotelCheckOut");
  const guestsValue = document.getElementById("hotelGuestsValue");
  const guestsCount = document.getElementById("hotelGuestsCount");
  const monthsContainer = document.getElementById("hotelCalendarMonths");

  if (!searchRow || !searchForm || !datesPicker || !guestsPicker || !datesDisplay || !guestsDisplay || !checkInInput || !checkOutInput || !guestsValue || !guestsCount || !monthsContainer) return;

  const toIsoDate = (date) => `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, "0")}-${String(date.getDate()).padStart(2, "0")}`;
  const today = new Date();
  today.setHours(0, 0, 0, 0);
  const todayIso = toIsoDate(today);
  let visibleMonth = checkInInput.value
    ? new Date(`${checkInInput.value}T12:00:00`)
    : new Date(today.getFullYear(), today.getMonth(), 1);
  visibleMonth = new Date(visibleMonth.getFullYear(), visibleMonth.getMonth(), 1);
  const weekdayLabels = ["D", "S", "T", "Q", "Q", "S", "S"];

  const formatDate = (value) => new Intl.DateTimeFormat("pt-BR", { day: "numeric", month: "short" })
    .format(new Date(`${value}T12:00:00`)).replace(".", "");
  const updateDateDisplay = () => {
    if (checkInInput.value && checkOutInput.value) {
      datesDisplay.textContent = `${formatDate(checkInInput.value)} – ${formatDate(checkOutInput.value)}`;
    } else if (checkInInput.value) {
      datesDisplay.textContent = `${formatDate(checkInInput.value)} – Adicionar saída`;
    } else {
      datesDisplay.textContent = "Insira as datas";
    }
  };
  const renderCalendar = () => {
    monthsContainer.replaceChildren();
    const selectedIn = checkInInput.value ? new Date(`${checkInInput.value}T12:00:00`) : null;
    const selectedOut = checkOutInput.value ? new Date(`${checkOutInput.value}T12:00:00`) : null;
    for (let offset = 0; offset < 2; offset++) {
      const month = new Date(visibleMonth.getFullYear(), visibleMonth.getMonth() + offset, 1);
      const year = month.getFullYear();
      const monthIndex = month.getMonth();
      const section = document.createElement("section");
      section.className = "calendar-month";
      const heading = document.createElement("h3");
      heading.className = "calendar-month-title";
      heading.textContent = new Intl.DateTimeFormat("pt-BR", { month: "long", year: "numeric" }).format(month);
      section.append(heading);

      const weekdays = document.createElement("div");
      weekdays.className = "calendar-weekdays";
      weekdayLabels.forEach((label) => {
        const dayLabel = document.createElement("span");
        dayLabel.textContent = label;
        weekdays.append(dayLabel);
      });
      section.append(weekdays);

      const days = document.createElement("div");
      days.className = "calendar-days";
      const firstWeekday = new Date(year, monthIndex, 1).getDay();
      const daysInMonth = new Date(year, monthIndex + 1, 0).getDate();
      for (let blank = 0; blank < firstWeekday; blank++) {
        const empty = document.createElement("span");
        empty.className = "calendar-day-empty";
        days.append(empty);
      }
      for (let dayNumber = 1; dayNumber <= daysInMonth; dayNumber++) {
        const date = new Date(year, monthIndex, dayNumber, 12);
        const isoDate = toIsoDate(date);
        const day = document.createElement("button");
        day.type = "button";
        day.className = "calendar-day";
        day.textContent = String(dayNumber);
        day.dataset.date = isoDate;
        day.disabled = date < today;
        day.setAttribute("aria-label", new Intl.DateTimeFormat("pt-BR", { dateStyle: "full" }).format(date));
        if (isoDate === checkInInput.value || isoDate === checkOutInput.value) day.classList.add("is-selected");
        if (selectedIn && selectedOut && date > selectedIn && date < selectedOut) day.classList.add("is-in-range");
        day.addEventListener("click", (event) => {
          event.stopPropagation();
          if (!checkInInput.value || checkOutInput.value) {
            checkInInput.value = isoDate;
            checkOutInput.value = "";
          } else if (isoDate < checkInInput.value) {
            checkInInput.value = isoDate;
          } else {
            checkOutInput.value = isoDate;
          }
          updateDateDisplay();
          renderCalendar();
        });
        days.append(day);
      }
      section.append(days);
      monthsContainer.append(section);
    }
    const firstMonth = new Date(today.getFullYear(), today.getMonth(), 1);
    const previousButton = document.getElementById("hotelCalendarPrevious");
    if (previousButton) previousButton.disabled = visibleMonth <= firstMonth;
  };
  let guestTotal = Math.max(1, Number(guestsValue.value) || 1);
  const updateGuestDisplay = () => {
    guestsValue.value = String(guestTotal);
    guestsCount.textContent = String(guestTotal);
    guestsDisplay.textContent = `${guestTotal} ${guestTotal === 1 ? "hóspede" : "hóspedes"}`;
    guestsPicker.querySelectorAll("[data-hotel-guest-change]").forEach((button) => {
      button.disabled = Number(button.dataset.hotelGuestChange) < 0 ? guestTotal <= 1 : guestTotal >= 16;
    });
  };
  const closePickers = () => {
    datesPicker.hidden = true;
    guestsPicker.hidden = true;
    datesDisplay.setAttribute("aria-expanded", "false");
    guestsDisplay.setAttribute("aria-expanded", "false");
    searchRow.querySelectorAll("[data-search-field]").forEach((field) => field.classList.remove("is-active"));
  };
  updateDateDisplay();
  updateGuestDisplay();
  renderCalendar();

  searchRow.querySelectorAll("[data-search-field]").forEach((field) => {
    field.addEventListener("click", () => {
      searchRow.querySelectorAll("[data-search-field]").forEach((item) => item.classList.toggle("is-active", item === field));
      datesPicker.hidden = !field.classList.contains("search-date-field");
      guestsPicker.hidden = !field.classList.contains("search-passenger-field");
      datesDisplay.setAttribute("aria-expanded", String(!datesPicker.hidden));
      guestsDisplay.setAttribute("aria-expanded", String(!guestsPicker.hidden));
    });
  });

  document.getElementById("hotelCalendarPrevious")?.addEventListener("click", (event) => {
    event.stopPropagation();
    visibleMonth = new Date(visibleMonth.getFullYear(), visibleMonth.getMonth() - 1, 1);
    renderCalendar();
  });
  document.getElementById("hotelCalendarNext")?.addEventListener("click", (event) => {
    event.stopPropagation();
    visibleMonth = new Date(visibleMonth.getFullYear(), visibleMonth.getMonth() + 1, 1);
    renderCalendar();
  });
  document.getElementById("hotelDatesClear")?.addEventListener("click", () => {
    checkInInput.value = "";
    checkOutInput.value = "";
    visibleMonth = new Date(today.getFullYear(), today.getMonth(), 1);
    updateDateDisplay();
    renderCalendar();
  });
  document.getElementById("hotelDatesDone")?.addEventListener("click", (event) => {
    event.stopPropagation();
    closePickers();
    searchForm.requestSubmit();
  });
  guestsPicker.querySelectorAll("[data-hotel-guest-change]").forEach((button) => {
    button.addEventListener("click", (event) => {
      event.stopPropagation();
      guestTotal = Math.max(1, Math.min(16, guestTotal + Number(button.dataset.hotelGuestChange)));
      updateGuestDisplay();
    });
  });
  document.getElementById("hotelGuestsDone")?.addEventListener("click", (event) => {
    event.stopPropagation();
    closePickers();
    searchForm.requestSubmit();
  });
  document.addEventListener("click", (event) => {
    if (!searchRow.contains(event.target)) closePickers();
  });
  document.addEventListener("keydown", (event) => {
    if (event.key === "Escape") closePickers();
  });
});
