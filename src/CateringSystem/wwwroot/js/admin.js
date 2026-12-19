document.addEventListener("DOMContentLoaded", () => {
  // Mobile sidebar toggle
  const sidebar = document.getElementById("adminSidebar");
  const toggleBtn = document.getElementById("adminSidebarToggle");
  if (sidebar && toggleBtn) {
    toggleBtn.addEventListener("click", () => {
      sidebar.classList.toggle("open");
    });
  }

  // Shared delete confirmation modal (replaces window.confirm)
  const deleteModalEl = document.getElementById("confirmDeleteModal");
  if (deleteModalEl && window.bootstrap) {
    const deleteForm = document.getElementById("confirmDeleteForm");
    const deleteMessage = document.getElementById("confirmDeleteMessage");
    const modal = new window.bootstrap.Modal(deleteModalEl);

    document.querySelectorAll("[data-delete-url]").forEach((btn) => {
      btn.addEventListener("click", () => {
        const url = btn.getAttribute("data-delete-url") || "";
        const label = btn.getAttribute("data-delete-label") || "this item";
        if (deleteForm) {
          deleteForm.setAttribute("action", url);
        }
        if (deleteMessage) {
          deleteMessage.textContent = `Are you sure you want to delete "${label}"? This action cannot be undone.`;
        }
        modal.show();
      });
    });
  }

  // Print buttons
  document.querySelectorAll("[data-print-page]").forEach((btn) => {
    btn.addEventListener("click", () => window.print());
  });

  // Dashboard Chart.js status breakdown
  const chartCanvas = document.getElementById("bookingStatusChart");
  if (chartCanvas && window.Chart) {
    const pending = Number(chartCanvas.dataset.pending || 0);
    const confirmed = Number(chartCanvas.dataset.confirmed || 0);
    const rejected = Number(chartCanvas.dataset.rejected || 0);
    const completed = Number(chartCanvas.dataset.completed || 0);

    new window.Chart(chartCanvas, {
      type: "doughnut",
      data: {
        labels: ["Pending", "Confirmed", "Completed", "Rejected"],
        datasets: [
          {
            data: [pending, confirmed, completed, rejected],
            backgroundColor: ["#E3A72F", "#0F4A40", "#2563EB", "#B5341F"],
            borderWidth: 1
          }
        ]
      },
      options: {
        responsive: true,
        plugins: {
          legend: {
            position: "bottom"
          }
        }
      }
    });
  }
});
