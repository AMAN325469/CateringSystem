document.addEventListener("DOMContentLoaded", () => {
  // Custom jQuery unobtrusive adapter for FutureOrTodayDateAttribute
  if (window.jQuery && window.jQuery.validator && window.jQuery.validator.unobtrusive) {
    window.jQuery.validator.addMethod("futureortoday", function (value) {
      if (!value) return true;
      const today = new Date();
      today.setHours(0, 0, 0, 0);
      const parts = value.split("-");
      if (parts.length !== 3) return false;
      const chosen = new Date(Number(parts[0]), Number(parts[1]) - 1, Number(parts[2]));
      return chosen >= today;
    });

    window.jQuery.validator.unobtrusive.adapters.addBool("futureortoday");
  }

  // Booking form live estimate & guest capacity advisory
  const packageSelect = document.getElementById("PackageId");
  const guestsInput = document.getElementById("Guests");
  const estimateBox = document.getElementById("booking-estimate-box");
  const estimateAmount = document.getElementById("booking-estimate-amount");
  const estimateDetails = document.getElementById("booking-estimate-details");
  const guestAdvisory = document.getElementById("booking-guest-advisory");

  function updateEstimate() {
    if (!packageSelect || !guestsInput || !estimateBox) return;

    const selectedOption = packageSelect.options[packageSelect.selectedIndex];
    const price = parseFloat(selectedOption?.dataset.price || "0");
    const minGuests = parseInt(selectedOption?.dataset.min || "0", 10);
    const maxGuests = parseInt(selectedOption?.dataset.max || "0", 10);
    const packageName = selectedOption?.dataset.name || "";
    const guests = parseInt(guestsInput.value || "0", 10);

    if (price > 0 && guests >= 10) {
      const total = price * guests;
      estimateBox.classList.remove("d-none");
      estimateAmount.textContent = "₹" + total.toLocaleString("en-IN", { minimumFractionDigits: 2, maximumFractionDigits: 2 });
      estimateDetails.textContent = `${guests} guests × ₹${price.toLocaleString("en-IN")} / plate (${packageName} Package). Non-binding estimate.`;
    } else {
      estimateBox.classList.add("d-none");
    }

    if (guestAdvisory) {
      if (price > 0 && guests > 0 && (guests < minGuests || guests > maxGuests)) {
        guestAdvisory.classList.remove("d-none");
        guestAdvisory.textContent = `Advisory: ${packageName} is typically designed for ${minGuests}–${maxGuests} guests. You can still submit this booking and our coordinator will tailor the quote.`;
      } else {
        guestAdvisory.classList.add("d-none");
      }
    }
  }

  if (packageSelect && guestsInput) {
    packageSelect.addEventListener("change", updateEstimate);
    guestsInput.addEventListener("input", updateEstimate);
    updateEstimate();
  }

  // Gallery lightbox
  const lightboxModalEl = document.getElementById("galleryLightboxModal");
  if (lightboxModalEl && window.bootstrap) {
    const lightboxImg = document.getElementById("galleryLightboxImg");
    const lightboxCaption = document.getElementById("galleryLightboxCaption");
    const modal = new window.bootstrap.Modal(lightboxModalEl);

    document.querySelectorAll("[data-gallery-item]").forEach((btn) => {
      btn.addEventListener("click", () => {
        if (lightboxImg) {
          lightboxImg.src = btn.getAttribute("data-img") || "";
          lightboxImg.alt = btn.getAttribute("data-caption") || "Catering gallery photo";
        }
        if (lightboxCaption) {
          lightboxCaption.textContent = btn.getAttribute("data-caption") || "";
        }
        modal.show();
      });
    });
  }

  // Print buttons
  document.querySelectorAll("[data-print-page]").forEach((btn) => {
    btn.addEventListener("click", () => window.print());
  });
});
