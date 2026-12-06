document.addEventListener("DOMContentLoaded", () => {
  const DOM = {
    filterHeaders: document.querySelectorAll(".filter-header"),
    sortTabs: document.querySelectorAll(".sort-tab"),
    priceSliders: document.querySelectorAll(".price-range .range-slider"),
    priceLabels: document.querySelectorAll(".price-labels span"),
    timeSliders: document.querySelectorAll(".time-range .range-slider"),
    timeLabels: document.querySelectorAll(".time-labels span"),
    newsletterForm: document.querySelector(".newsletter-form"),
    flightCardsContainer: document.querySelector(".flight-cards"),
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

  const carouselArrows = document.querySelectorAll(".carousel-arrow");
  const updateCarouselArrows = (carouselId) => {
    const track = document.getElementById(carouselId);
    if (!track) return;
    document
      .querySelectorAll(`.carousel-arrow[data-carousel-target="${carouselId}"]`)
      .forEach((arrow) => {
        const direction = Number(arrow.dataset.direction);
        arrow.disabled = direction < 0
          ? track.scrollLeft <= 2
          : track.scrollLeft + track.clientWidth >= track.scrollWidth - 2;
      });
  };

  carouselArrows.forEach((arrow) => {
    const carouselId = arrow.dataset.carouselTarget;
    const track = document.getElementById(carouselId);
    if (!track) return;
    arrow.addEventListener("click", () => {
      const card = track.querySelector(".flight-card");
      const gap = Number.parseFloat(getComputedStyle(track).gap) || 16;
      const distance = card ? card.getBoundingClientRect().width + gap : track.clientWidth * 0.8;
      track.scrollBy({ left: Number(arrow.dataset.direction) * distance * 2, behavior: "smooth" });
    });
    track.addEventListener("scroll", () => updateCarouselArrows(carouselId));
    updateCarouselArrows(carouselId);
  });

  window.addEventListener("resize", () => {
    document.querySelectorAll(".flight-carousel-track").forEach((track) => updateCarouselArrows(track.id));
  });

  const searchRow = document.getElementById("flightListingSearchRow");
  const searchForm = document.getElementById("flightListingSearchForm");
  const datePicker = document.getElementById("flightDatePicker");
  const dateDisplay = document.getElementById("flightDatesDisplay");
  const departureInput = document.getElementById("flightDepartureDate");
  const returnInput = document.getElementById("flightReturnDate");
  const flexibleInput = document.getElementById("flightFlexibleDays");
  const monthsContainer = document.getElementById("flightCalendarMonths");
  const routeField = searchRow?.querySelector(".search-route-field");
  const routeInput = document.getElementById("flightRouteInput");
  const routePicker = document.getElementById("flightRoutePicker");
  const routeSuggestionList = document.getElementById("flightRouteSuggestions");
  const routeEmptyMessage = document.getElementById("flightRouteEmpty");
  const tripTypeField = searchRow?.querySelector(".search-trip-field");
  const tripTypePicker = document.getElementById("flightTripTypePicker");
  const tripTypeTrigger = document.getElementById("flightTripTypeTrigger");
  const tripTypeValue = document.getElementById("flightTripTypeValue");
  const tripTypeDisplay = document.getElementById("flightTripTypeDisplay");
  const passengerPicker = document.getElementById("flightPassengerPicker");
  const passengerDisplay = document.getElementById("flightPassengersDisplay");

  if (searchRow && datePicker && dateDisplay && departureInput && returnInput && monthsContainer) {
    const dateField = dateDisplay.closest("[data-search-field]");
    const weekdayLabels = ["D", "S", "T", "Q", "Q", "S", "S"];
    const today = new Date();
    today.setHours(0, 0, 0, 0);
    let visibleMonth = new Date(today.getFullYear(), today.getMonth(), 1);
    let departureDate = departureInput.value ? new Date(`${departureInput.value}T12:00:00`) : null;
    let returnDate = returnInput.value ? new Date(`${returnInput.value}T12:00:00`) : null;
    let flexibleDays = Number(flexibleInput?.value || 0);
    if (departureDate) visibleMonth = new Date(departureDate.getFullYear(), departureDate.getMonth(), 1);

    const toIsoDate = (date) => {
      const year = date.getFullYear();
      const month = String(date.getMonth() + 1).padStart(2, "0");
      const day = String(date.getDate()).padStart(2, "0");
      return `${year}-${month}-${day}`;
    };

    const formatShortDate = (date) => new Intl.DateTimeFormat("pt-BR", {
      day: "numeric",
      month: "short",
    }).format(date).replace(" de ", " ").replace(".", "");

    const updateDateFields = () => {
      departureInput.value = departureDate ? toIsoDate(departureDate) : "";
      returnInput.value = returnDate ? toIsoDate(returnDate) : "";
      if (flexibleInput) flexibleInput.value = String(flexibleDays);

      if (!departureDate) {
        dateDisplay.value = "";
        dateDisplay.placeholder = "Insira as datas";
      } else if (!returnDate) {
        dateDisplay.value = `${formatShortDate(departureDate)} – Adicionar volta`;
      } else {
        dateDisplay.value = `${formatShortDate(departureDate)} – ${formatShortDate(returnDate)} ${returnDate.getFullYear()}`;
      }

      if (flexibleDays > 0 && dateDepartureComplete()) {
        dateDisplay.value += ` (± ${flexibleDays} dias)`;
      }
    };

    function dateDepartureComplete() {
      return Boolean(departureDate && returnDate);
    }

    const updateCalendarRange = () => {
      monthsContainer.querySelectorAll(".calendar-month").forEach((monthSection) => {
        const dates = [...monthSection.querySelectorAll(".calendar-day")];
        dates.forEach((dateButton) => dateButton.classList.remove("is-in-range"));

        const rangeEnd = returnDate;
        if (!departureDate || !rangeEnd || toIsoDate(departureDate) === toIsoDate(rangeEnd)) return;

        const rangeStart = departureDate <= rangeEnd ? departureDate : rangeEnd;
        const finalDate = departureDate <= rangeEnd ? rangeEnd : departureDate;
        dates.forEach((dateButton) => {
          const calendarDate = new Date(`${dateButton.dataset.date}T12:00:00`);
          if (calendarDate > rangeStart && calendarDate < finalDate) {
            dateButton.classList.add("is-in-range");
          }
        });
      });
    };

    const renderCalendar = () => {
      monthsContainer.replaceChildren();
      for (let offset = 0; offset < 2; offset++) {
        const month = new Date(visibleMonth.getFullYear(), visibleMonth.getMonth() + offset, 1);
        const year = month.getFullYear();
        const monthIndex = month.getMonth();
        const firstWeekday = new Date(year, monthIndex, 1).getDay();
        const daysInMonth = new Date(year, monthIndex + 1, 0).getDate();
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
        for (let blank = 0; blank < firstWeekday; blank++) {
          const empty = document.createElement("span");
          empty.className = "calendar-day-empty";
          days.append(empty);
        }

        for (let dayNumber = 1; dayNumber <= daysInMonth; dayNumber++) {
          const date = new Date(year, monthIndex, dayNumber, 12);
          const button = document.createElement("button");
          button.type = "button";
          button.className = "calendar-day";
          button.textContent = String(dayNumber);
          button.setAttribute("aria-label", new Intl.DateTimeFormat("pt-BR", { dateStyle: "full" }).format(date));
          button.disabled = date < today;
          button.dataset.date = toIsoDate(date);

          const isDeparture = departureDate && toIsoDate(date) === toIsoDate(departureDate);
          const isReturn = returnDate && toIsoDate(date) === toIsoDate(returnDate);
          if (isDeparture || isReturn) button.classList.add("is-selected");

          button.addEventListener("mouseenter", () => {
            button.classList.add("is-hovered");
          });
          button.addEventListener("mouseleave", () => {
            button.classList.remove("is-hovered");
          });

          button.addEventListener("click", (event) => {
            event.stopPropagation();
            if (!departureDate || returnDate) {
              departureDate = date;
              returnDate = null;
            } else if (date < departureDate) {
              returnDate = departureDate;
              departureDate = date;
            } else {
              returnDate = date;
            }
            updateDateFields();
            renderCalendar();
          });
          days.append(button);
        }

        section.append(days);
        monthsContainer.append(section);
      }
      updateCalendarRange();
    };

    const openDatePicker = () => {
      datePicker.hidden = false;
      dateField?.classList.add("is-active");
      renderCalendar();
    };

    const closeDatePicker = () => {
      datePicker.hidden = true;
      dateField?.classList.remove("is-active");
    };

    const closeTripTypePicker = () => {
      if (!tripTypePicker) return;
      tripTypePicker.hidden = true;
      tripTypeTrigger?.setAttribute("aria-expanded", "false");
    };

    const openTripTypePicker = () => {
      if (!tripTypePicker) return;
      closeDatePicker();
      closeRoutePicker();
      closePassengerPicker();
      tripTypePicker.hidden = false;
      tripTypeTrigger?.setAttribute("aria-expanded", "true");
    };

    const closePassengerPicker = () => {
      if (!passengerPicker) return;
      passengerPicker.hidden = true;
      passengerDisplay?.setAttribute("aria-expanded", "false");
    };

    const openPassengerPicker = () => {
      if (!passengerPicker) return;
      closeDatePicker();
      closeRoutePicker();
      closeTripTypePicker();
      passengerPicker.hidden = false;
      passengerDisplay?.setAttribute("aria-expanded", "true");
    };

    const closeRoutePicker = () => {
      if (!routePicker) return;
      routePicker.hidden = true;
      routeInput?.setAttribute("aria-expanded", "false");
    };

    const filterRouteSuggestions = () => {
      if (!routeInput || !routeSuggestionList) return;
      const searchTerm = routeInput.value.trim().toLocaleLowerCase("pt-BR");
      const suggestions = [...routeSuggestionList.querySelectorAll(".route-suggestion")];
      let visibleCount = 0;
      suggestions.forEach((suggestion) => {
        const matches = suggestion.dataset.routeValue.toLocaleLowerCase("pt-BR").includes(searchTerm);
        suggestion.hidden = !matches;
        if (matches) visibleCount++;
      });

      const recentSuggestion = routePicker?.querySelector(".recent-route-suggestion");
      if (recentSuggestion) {
        recentSuggestion.hidden = Boolean(searchTerm) && !recentSuggestion.dataset.routeValue.toLocaleLowerCase("pt-BR").includes(searchTerm);
      }
      if (routeEmptyMessage) routeEmptyMessage.hidden = visibleCount > 0 || searchTerm.length === 0;
    };

    const openRoutePicker = () => {
      if (!routePicker) return;
      closeDatePicker();
      closeTripTypePicker();
      closePassengerPicker();
      routePicker.hidden = false;
      routeInput?.setAttribute("aria-expanded", "true");
      filterRouteSuggestions();
    };

    updateDateFields();
    renderCalendar();
    const previousCalendarButton = document.getElementById("flightCalendarPrevious");
    if (previousCalendarButton) previousCalendarButton.disabled = visibleMonth <= new Date(today.getFullYear(), today.getMonth(), 1);

    searchRow.querySelectorAll("[data-search-field]").forEach((field) => {
      field.addEventListener("click", () => {
        searchRow.querySelectorAll("[data-search-field]").forEach((item) => item.classList.remove("is-active"));
        field.classList.add("is-active");
        if (field.classList.contains("search-route-field")) openRoutePicker();
        else closeRoutePicker();
        if (field.classList.contains("search-date-field")) openDatePicker();
        else closeDatePicker();
        if (field.classList.contains("search-trip-field")) openTripTypePicker();
        else closeTripTypePicker();
        if (field.classList.contains("search-passenger-field")) openPassengerPicker();
        else closePassengerPicker();
      });
    });

    tripTypePicker?.querySelectorAll("[data-trip-type]").forEach((option) => {
      option.addEventListener("click", (event) => {
        event.preventDefault();
        event.stopPropagation();
        if (tripTypeValue) tripTypeValue.value = option.dataset.tripType || "";
        const label = option.querySelector("strong")?.textContent || "Qualquer tipo";
        if (tripTypeDisplay) tripTypeDisplay.textContent = label;
        tripTypePicker.querySelectorAll("[data-trip-type]").forEach((item) => item.classList.toggle("selected", item === option));
        tripTypeField?.classList.add("is-active");
        closeTripTypePicker();
        searchForm?.requestSubmit();
      });
    });

    const passengerCounts = {
      adults: Number(document.getElementById("flightAdultsValue")?.value || 1),
      children: Number(document.getElementById("flightChildrenValue")?.value || 0),
      infants: Number(document.getElementById("flightInfantsValue")?.value || 0),
      pets: Number(document.getElementById("flightPetsValue")?.value || 0),
    };
    const passengerMinimums = { adults: 1, children: 0, infants: 0, pets: 0 };

    const updatePassengerSummary = () => {
      Object.entries(passengerCounts).forEach(([key, count]) => {
        const hiddenInput = document.getElementById(`flight${key[0].toUpperCase()}${key.slice(1)}Value`);
        const countLabel = document.getElementById(`flight${key[0].toUpperCase()}${key.slice(1)}Count`);
        if (hiddenInput) hiddenInput.value = String(count);
        if (countLabel) countLabel.textContent = String(count);
        passengerPicker?.querySelectorAll(`[data-passenger-key="${key}"]`).forEach((button) => {
          const direction = Number(button.dataset.passengerChange);
          button.disabled = direction < 0 ? count <= passengerMinimums[key] : count >= 9;
        });
      });

      if (!passengerDisplay) return;
      const travelerCount = passengerCounts.adults + passengerCounts.children + passengerCounts.infants;
      const travelerLabel = travelerCount === 1 ? "passageiro" : "passageiros";
      const petLabel = passengerCounts.pets === 1 ? "animal" : "animais";
      passengerDisplay.value = `${travelerCount} ${travelerLabel}${passengerCounts.pets ? ` · ${passengerCounts.pets} ${petLabel}` : ""}`;
    };

    passengerPicker?.querySelectorAll("[data-passenger-change]").forEach((button) => {
      button.addEventListener("click", (event) => {
        event.preventDefault();
        event.stopPropagation();
        const key = button.dataset.passengerKey;
        if (!key || !(key in passengerCounts)) return;
        passengerCounts[key] = Math.min(9, Math.max(passengerMinimums[key], passengerCounts[key] + Number(button.dataset.passengerChange)));
        updatePassengerSummary();
      });
    });

    updatePassengerSummary();

    routeInput?.addEventListener("focus", openRoutePicker);
    routeInput?.addEventListener("input", filterRouteSuggestions);
    routePicker?.querySelectorAll(".route-suggestion").forEach((suggestion) => {
      suggestion.addEventListener("click", (event) => {
        event.preventDefault();
        event.stopPropagation();
        if (routeInput) routeInput.value = suggestion.dataset.routeValue;
        routeField?.classList.add("is-active");
        closeRoutePicker();
        searchForm?.requestSubmit();
      });
    });

    document.getElementById("flightCalendarPrevious")?.addEventListener("click", () => {
      visibleMonth = new Date(visibleMonth.getFullYear(), visibleMonth.getMonth() - 1, 1);
      const previousButton = document.getElementById("flightCalendarPrevious");
      if (previousButton) previousButton.disabled = visibleMonth <= new Date(today.getFullYear(), today.getMonth(), 1);
      renderCalendar();
    });
    document.getElementById("flightCalendarNext")?.addEventListener("click", () => {
      visibleMonth = new Date(visibleMonth.getFullYear(), visibleMonth.getMonth() + 1, 1);
      const previousButton = document.getElementById("flightCalendarPrevious");
      if (previousButton) previousButton.disabled = visibleMonth <= new Date(today.getFullYear(), today.getMonth(), 1);
      renderCalendar();
    });

    document.querySelectorAll("[data-flex-days]").forEach((option) => {
      option.addEventListener("click", () => {
        flexibleDays = Number(option.dataset.flexDays || 0);
        document.querySelectorAll("[data-flex-days]").forEach((item) => item.classList.toggle("active", item === option));
        updateDateFields();
      });
    });

    document.querySelectorAll("[data-date-mode]").forEach((tab) => {
      tab.addEventListener("click", () => {
        document.querySelectorAll("[data-date-mode]").forEach((item) => item.classList.toggle("active", item === tab));
      });
    });

    document.getElementById("flightDateClear")?.addEventListener("click", () => {
      departureDate = null;
      returnDate = null;
      flexibleDays = 0;
      document.querySelectorAll("[data-flex-days]").forEach((item) => item.classList.toggle("active", item.dataset.flexDays === "0"));
      updateDateFields();
      renderCalendar();
    });
    document.getElementById("flightDateDone")?.addEventListener("click", () => {
      closeDatePicker();
      searchForm?.requestSubmit();
    });

    document.getElementById("flightPassengerDone")?.addEventListener("click", (event) => {
      event.preventDefault();
      event.stopPropagation();
      closePassengerPicker();
      searchForm?.requestSubmit();
    });

    document.addEventListener("click", (event) => {
      if (!searchRow.contains(event.target)) {
        closeDatePicker();
        closeRoutePicker();
        closeTripTypePicker();
        closePassengerPicker();
        searchRow.querySelectorAll("[data-search-field]").forEach((field) => field.classList.remove("is-active"));
      }
    });
    document.addEventListener("keydown", (event) => {
      if (event.key === "Escape" && !datePicker.hidden) closeDatePicker();
      if (event.key === "Escape" && routePicker && !routePicker.hidden) closeRoutePicker();
      if (event.key === "Escape" && tripTypePicker && !tripTypePicker.hidden) closeTripTypePicker();
      if (event.key === "Escape" && passengerPicker && !passengerPicker.hidden) closePassengerPicker();
    });
  }

  DOM.sortTabs.forEach((tab) => {
    tab.addEventListener("click", () => {
      DOM.sortTabs.forEach((t) => t.classList.remove("active"));
      tab.classList.add("active");
    });
  });

  DOM.flightCardsContainer?.addEventListener("click", (e) => {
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

  const updateTimeLabel = (val, labelElement) => {
    if (!labelElement) return;
    const hours = parseInt(val);
    const ampm = hours >= 12 && hours < 24 ? "pm" : "am";
    const displayHours = hours % 12 || 12;
    labelElement.textContent =
      hours === 24
        ? "11:59pm"
        : `${displayHours.toString().padStart(2, "0")}:00${ampm}`;
  };

  if (DOM.timeSliders.length === 2) {
    const [minTimeSlider, maxTimeSlider] = DOM.timeSliders;
    const [minTimeLabel, maxTimeLabel] = DOM.timeLabels;

    minTimeSlider.addEventListener("input", () => {
      const min = parseInt(minTimeSlider.value);
      const max = parseInt(maxTimeSlider.value);
      if (min > max) {
        minTimeSlider.value = max;
        updateTimeLabel(max, minTimeLabel);
      } else {
        updateTimeLabel(min, minTimeLabel);
      }
    });

    maxTimeSlider.addEventListener("input", () => {
      const min = parseInt(minTimeSlider.value);
      const max = parseInt(maxTimeSlider.value);
      if (max < min) {
        maxTimeSlider.value = min;
        updateTimeLabel(min, maxTimeLabel);
      } else {
        updateTimeLabel(max, maxTimeLabel);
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
});

function applySort(order) {
  const sortInput = document.getElementById("sortOrderInput");
  const filterForm = document.getElementById("filterForm");
  if (sortInput && filterForm) {
    sortInput.value = order;
    filterForm.submit();
  }
}

function updateCardPrice(cardId) {
  const card = document.getElementById(cardId);
  if (!card) return;

  const checkboxes = card.querySelectorAll(
    '.itinerary-row input[type="checkbox"]',
  );
  const cbArr = Array.from(checkboxes);
  if (cbArr.length > 0 && cbArr.every((cb) => !cb.checked)) {
    cbArr[0].checked = true;
  }

  let total = 0;
  let ida = false,
    volta = false;
  if (cbArr[0]) ida = cbArr[0].checked;
  if (cbArr[1]) volta = cbArr[1].checked;

  cbArr.forEach((cb) => {
    if (cb.checked) {
      total += parseFloat(cb.dataset.price) || 0;
    }
  });

  const priceEl = document.getElementById("price-" + cardId);
  if (priceEl) {
    priceEl.textContent = "R$ " + total.toFixed(2).replace(".", ",");
  }

  const link = document.getElementById("link-" + cardId);
  if (link) {
    const base = link.href.split("?")[0];
    link.href = base + "?ida=" + ida + "&volta=" + volta;
  }
}
