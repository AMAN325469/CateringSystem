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

// Interactive UX Motions: Navbar scroll state, Scroll-Reveal, Animated Counters, and Menu Quick Search
document.addEventListener("DOMContentLoaded", () => {
  const navbar = document.querySelector(".rr-navbar");
  if (navbar) {
    const onScroll = () => {
      navbar.classList.toggle("scrolled", window.scrollY > 12);
    };
    window.addEventListener("scroll", onScroll, { passive: true });
    onScroll();
  }

  const prefersReduced = window.matchMedia("(prefers-reduced-motion: reduce)").matches;
  const revealEls = document.querySelectorAll(".rr-reveal");

  if (prefersReduced || !("IntersectionObserver" in window)) {
    revealEls.forEach((el) => el.classList.add("is-visible"));
  } else {
    const observer = new IntersectionObserver(
      (entries) => {
        entries.forEach((entry) => {
          if (entry.isIntersecting) {
            entry.target.classList.add("is-visible");
            observer.unobserve(entry.target);
          }
        });
      },
      { threshold: 0.12 }
    );
    revealEls.forEach((el, idx) => {
      el.style.transitionDelay = `${Math.min((idx % 4) * 70, 210)}ms`;
      observer.observe(el);
    });
  }

  // Animated stat counters
  document.querySelectorAll(".rr-counter").forEach((el) => {
    const target = parseInt(el.dataset.target || "0", 10);
    if (!target || prefersReduced) return;
    let current = 0;
    const step = Math.max(1, Math.ceil(target / 35));
    const timer = setInterval(() => {
      current = Math.min(target, current + step);
      el.textContent = current.toLocaleString("en-IN");
      if (current >= target) clearInterval(timer);
    }, 22);
  });

  // Live Menu Quick Search
  const menuSearch = document.getElementById("menuQuickSearch");
  if (menuSearch) {
    const cards = document.querySelectorAll("[data-menu-card]");
    menuSearch.addEventListener("input", () => {
      const q = menuSearch.value.trim().toLowerCase();
      cards.forEach((card) => {
        const text = card.getAttribute("data-dish-name") || "";
        card.classList.toggle("d-none", q.length > 0 && !text.includes(q));
      });
    });
  }
});
