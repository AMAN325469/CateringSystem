document.addEventListener("DOMContentLoaded", () => {
  const navbar = document.querySelector(".rr-navbar");
  if (navbar) {
    const onScroll = () => navbar.classList.toggle("scrolled", window.scrollY > 12);
    window.addEventListener("scroll", onScroll, { passive: true });
    onScroll();
  }

  // Scroll-reveal animations
  const prefersReduced = window.matchMedia("(prefers-reduced-motion: reduce)").matches;
  const revealEls = document.querySelectorAll(".rr-reveal");
  if (prefersReduced || !("IntersectionObserver" in window)) {
    revealEls.forEach((el) => el.classList.add("is-visible"));
  } else {
    const obs = new IntersectionObserver((entries) => {
      entries.forEach((e) => {
        if (e.isIntersecting) {
          e.target.classList.add("is-visible");
          obs.unobserve(e.target);
        }
      });
    }, { threshold: 0.12 });
    revealEls.forEach((el, idx) => {
      el.style.transitionDelay = `${Math.min((idx % 4) * 70, 210)}ms`;
      obs.observe(el);
    });
  }

  // Animated counters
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

  // Menu category filter & quick search
  let activeCat = "All";
  const menuCards = document.querySelectorAll("[data-menu-card]");
  const menuSearch = document.getElementById("menuQuickSearch");
  const catButtons = document.querySelectorAll("[data-cat-btn]");

  function filterMenu() {
    const q = (menuSearch?.value || "").trim().toLowerCase();
    menuCards.forEach((card) => {
      const cat = card.getAttribute("data-category") || "";
      const text = card.getAttribute("data-dish-name") || "";
      const catMatch = activeCat === "All" || cat === activeCat;
      const searchMatch = q.length === 0 || text.includes(q);
      card.classList.toggle("d-none", !(catMatch && searchMatch));
    });
  }

  catButtons.forEach((btn) => {
    btn.addEventListener("click", () => {
      activeCat = btn.getAttribute("data-cat-btn") || "All";
      catButtons.forEach((b) => {
        const isSel = b === btn;
        b.classList.toggle("active", isSel);
        b.classList.toggle("bg-success", isSel);
        b.classList.toggle("text-white", isSel);
        b.classList.toggle("border", !isSel);
        b.classList.toggle("bg-white", !isSel);
        b.classList.toggle("text-dark", !isSel);
      });
      filterMenu();
    });
  });

  if (menuSearch) {
    menuSearch.addEventListener("input", filterMenu);
  }

  // Package choose buttons
  const packageSelect = document.getElementById("PackageId");
  const guestsInput = document.getElementById("Guests");
  const estimateBox = document.getElementById("booking-estimate-box");
  const estimateAmount = document.getElementById("booking-estimate-amount");
  const estimateDetails = document.getElementById("booking-estimate-details");
  const guestAdvisory = document.getElementById("booking-guest-advisory");

  function updateEstimate() {
    if (!packageSelect || !guestsInput || !estimateBox) return;
    const opt = packageSelect.options[packageSelect.selectedIndex];
    const price = parseFloat(opt?.dataset.price || "0");
    const min = parseInt(opt?.dataset.min || "0", 10);
    const max = parseInt(opt?.dataset.max || "0", 10);
    const name = opt?.dataset.name || "";
    const guests = parseInt(guestsInput.value || "0", 10);

    if (price > 0 && guests >= 10) {
      estimateBox.classList.remove("d-none");
      estimateAmount.textContent = "₹" + (price * guests).toLocaleString("en-IN", { minimumFractionDigits: 2, maximumFractionDigits: 2 });
      estimateDetails.textContent = `${guests} guests × ₹${price.toLocaleString("en-IN")} / plate (${name} Package). Non-binding estimate.`;
    } else {
      estimateBox.classList.add("d-none");
    }

    if (guestAdvisory) {
      if (price > 0 && guests > 0 && (guests < min || guests > max)) {
        guestAdvisory.classList.remove("d-none");
        guestAdvisory.textContent = `Advisory: ${name} is typically designed for ${min}–${max} guests. You can still submit this booking.`;
      } else {
        guestAdvisory.classList.add("d-none");
      }
    }
  }

  document.querySelectorAll("[data-choose-package]").forEach((btn) => {
    btn.addEventListener("click", () => {
      if (packageSelect) {
        packageSelect.value = btn.getAttribute("data-choose-package") || "";
        updateEstimate();
      }
    });
  });

  if (packageSelect && guestsInput) {
    packageSelect.addEventListener("change", updateEstimate);
    guestsInput.addEventListener("input", updateEstimate);
    const dateInput = document.getElementById("EventDate");
    if (dateInput) {
      const d = new Date();
      dateInput.min = d.toISOString().split("T")[0];
      d.setDate(d.getDate() + 14);
      dateInput.value = d.toISOString().split("T")[0];
    }
    updateEstimate();
  }

  // Static Demo Booking submission (localStorage)
  const bookingForm = document.getElementById("staticBookingForm");
  const bookingResult = document.getElementById("staticBookingResult");
  if (bookingForm && bookingResult) {
    bookingForm.addEventListener("submit", (e) => {
      e.preventDefault();
      if (!bookingForm.checkValidity()) {
        bookingForm.classList.add("was-validated");
        return;
      }
      const now = new Date();
      const ymd = now.toISOString().slice(0, 10).replace(/-/g, "");
      const rand = Math.floor(1000 + Math.random() * 9000);
      const ref = `BMC-${ymd}-${rand}`;
      const opt = packageSelect.options[packageSelect.selectedIndex];
      const record = {
        ref,
        name: document.getElementById("Name").value.trim(),
        email: document.getElementById("Email").value.trim().toLowerCase(),
        eventType: document.getElementById("EventType").value,
        eventDate: document.getElementById("EventDate").value,
        guests: parseInt(guestsInput.value, 10),
        packageName: opt.dataset.name,
        price: parseFloat(opt.dataset.price),
        status: "Pending"
      };
      const store = JSON.parse(localStorage.getItem("rr_demo_bookings") || "[]");
      store.push(record);
      localStorage.setItem("rr_demo_bookings", JSON.stringify(store));

      document.getElementById("createdRefCode").textContent = ref;
      bookingResult.classList.remove("d-none");
      bookingForm.reset();
      bookingForm.classList.remove("was-validated");
      updateEstimate();
    });
  }

  // Track booking demo lookup
  const trackForm = document.getElementById("staticTrackForm");
  const trackOutput = document.getElementById("staticTrackOutput");
  if (trackForm && trackOutput) {
    trackForm.addEventListener("submit", (e) => {
      e.preventDefault();
      const ref = document.getElementById("TrackRef").value.trim().toUpperCase();
      const email = document.getElementById("TrackEmail").value.trim().toLowerCase();
      const store = JSON.parse(localStorage.getItem("rr_demo_bookings") || "[]");
      const found = store.find((b) => b.ref === ref && b.email === email);
      if (!found) {
        trackOutput.innerHTML = `<div class="alert alert-warning mb-0">No matching demo booking found in this browser's local storage. Submit a booking above first!</div>`;
      } else {
        trackOutput.innerHTML = `
          <div class="p-3 bg-light border rounded">
            <div class="d-flex justify-content-between align-items-center mb-2">
              <strong class="font-monospace">${found.ref}</strong>
              <span class="badge bg-warning text-dark">${found.status}</span>
            </div>
            <div class="small text-muted">${found.eventType} on ${found.eventDate} &bull; ${found.guests} guests &bull; ${found.packageName} Package</div>
          </div>`;
      }
    });
  }

  // Gallery Lightbox
  const lightboxEl = document.getElementById("galleryLightboxModal");
  if (lightboxEl && window.bootstrap) {
    const imgEl = document.getElementById("galleryLightboxImg");
    const capEl = document.getElementById("galleryLightboxCaption");
    const modal = new window.bootstrap.Modal(lightboxEl);
    document.querySelectorAll("[data-gallery-item]").forEach((btn) => {
      btn.addEventListener("click", () => {
        if (imgEl) imgEl.src = btn.getAttribute("data-img") || "";
        if (capEl) capEl.textContent = btn.getAttribute("data-caption") || "";
        modal.show();
      });
    });
  }
});
