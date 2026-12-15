// Mobil menü, proje filtreleme ve video penceresi
document.addEventListener("DOMContentLoaded", () => {
  const toggle = document.querySelector(".menu-toggle");
  const nav = document.querySelector(".nav");
  if (toggle && nav) {
    toggle.addEventListener("click", () => {
      const isOpen = nav.classList.toggle("open");
      toggle.setAttribute("aria-expanded", String(isOpen));
      toggle.textContent = isOpen ? "×" : "☰";
    });
  }

  const filterButtons = document.querySelectorAll(".filter-btn");
  const projectCards = document.querySelectorAll(".portfolio-grid .project-card");
  filterButtons.forEach(button => {
    button.addEventListener("click", () => {
      filterButtons.forEach(item => item.classList.remove("active"));
      button.classList.add("active");
      const filter = button.dataset.filter;
      projectCards.forEach(card => {
        card.hidden = filter !== "all" && card.dataset.category !== filter;
      });
    });
  });

  // YouTube / Vimeo videolarını sayfadan ayrılmadan oynatır.
  const modal = document.createElement("div");
  modal.className = "video-modal";
  modal.hidden = true;
  modal.innerHTML = '<div class="video-modal-inner"><button type="button" class="video-close" aria-label="Kapat">×</button></div>';
  document.body.appendChild(modal);
  const inner = modal.querySelector(".video-modal-inner");

  const closeVideo = () => {
    const frame = inner.querySelector("iframe");
    if (frame) frame.remove();
    modal.hidden = true;
  };

  document.addEventListener("click", event => {
    const link = event.target.closest("[data-embed]");
    if (!link) return;
    event.preventDefault();
    const frame = document.createElement("iframe");
    frame.src = link.dataset.embed;
    frame.allow = "autoplay; fullscreen; picture-in-picture";
    frame.allowFullscreen = true;
    inner.appendChild(frame);
    modal.hidden = false;
  });

  modal.addEventListener("click", event => {
    if (event.target === modal || event.target.classList.contains("video-close")) closeVideo();
  });
  document.addEventListener("keydown", event => {
    if (event.key === "Escape" && !modal.hidden) closeVideo();
  });
});
