(() => {
  const SAVED_KEY = "mhgt-saved";
  const LEGACY_CART_KEY = "mhgt-cart";
  const THEME_KEY = "mhgt-theme";

  function loadSavedIds() {
    try {
      const raw = JSON.parse(localStorage.getItem(SAVED_KEY) || "null");
      if (Array.isArray(raw)) return raw;
      const legacy = JSON.parse(localStorage.getItem(LEGACY_CART_KEY) || "[]");
      return Array.isArray(legacy) ? legacy.map(item => item.id).filter(Boolean) : [];
    } catch {
      return [];
    }
  }

  let savedIds = loadSavedIds();

  function formatMoney(v) {
    return new Intl.NumberFormat("vi-VN").format(v) + "đ";
  }

  function updateSavedCount() {
    document.querySelectorAll("[data-saved-count]").forEach(el => {
      el.textContent = savedIds.length;
    });
  }

  function persistSaved() {
    localStorage.setItem(SAVED_KEY, JSON.stringify(savedIds));
    updateSavedCount();
  }

  function showToast(msg) {
    if (!msg) return;
    let el = document.querySelector(".toast-notice");
    if (!el) {
      el = document.createElement("div");
      el.className = "toast-notice";
      document.body.appendChild(el);
    }
    el.textContent = msg;
    el.classList.add("is-visible");
    clearTimeout(window._toastTimer);
    window._toastTimer = setTimeout(() => el.classList.remove("is-visible"), 2200);
  }

  function syncToggleButtons() {
    document.querySelectorAll("[data-toggle-save]").forEach(btn => {
      const id = btn.dataset.toggleSave;
      const label = btn.querySelector("[data-save-label]");
      if (label) {
        label.textContent = savedIds.includes(id) ? "Đã lưu để xem sau" : "Lưu lại xem sau";
      }
    });
  }

  function syncSavedPage() {
    const listContainer = document.querySelector("[data-saved-list]");
    if (!listContainer) return;

    const rows = Array.from(listContainer.querySelectorAll("[data-saved-item]"));
    let visibleCount = 0;
    let total = 0;

    rows.forEach(row => {
      const id = row.dataset.savedItem;
      const isSaved = savedIds.includes(id);
      row.classList.toggle("hidden", !isSaved);
      if (isSaved) {
        visibleCount++;
        total += Number(row.dataset.price || 0);
      }
    });

    const emptyState = document.querySelector("[data-saved-empty]");
    if (emptyState) emptyState.classList.toggle("hidden", visibleCount > 0);

    const summaryCount = document.querySelector("[data-saved-summary-count]");
    if (summaryCount) summaryCount.textContent = `${visibleCount} món`;

    const summaryTotal = document.querySelector("[data-saved-total]");
    if (summaryTotal) summaryTotal.textContent = formatMoney(total);

    const clearBtn = document.querySelector("#clear-saved-btn");
    if (clearBtn) clearBtn.classList.toggle("hidden", visibleCount === 0);
  }

  updateSavedCount();
  syncToggleButtons();
  syncSavedPage();

  const initialToast = document.body.dataset.toast;
  if (initialToast) showToast(initialToast);

  document.addEventListener("click", e => {
    const themeBtn = e.target.closest("#theme-toggle");
    if (themeBtn) {
      const isDark = document.documentElement.getAttribute("data-theme") === "dark";
      const next = isDark ? "light" : "dark";
      document.documentElement.setAttribute("data-theme", next);
      localStorage.setItem(THEME_KEY, next);
      return;
    }

    const mobileBtn = e.target.closest("#mobile-nav-btn");
    if (mobileBtn) {
      const mobileNav = document.querySelector("#mobile-nav");
      if (mobileNav) mobileNav.classList.toggle("hidden");
      return;
    }

    const toggleSaveBtn = e.target.closest("[data-toggle-save]");
    if (toggleSaveBtn) {
      const id = toggleSaveBtn.dataset.toggleSave;
      if (savedIds.includes(id)) {
        savedIds = savedIds.filter(item => item !== id);
        showToast("Đã bỏ khỏi danh sách lưu");
      } else {
        savedIds.push(id);
        showToast("Đã lưu món này lại rồi nhé");
      }
      persistSaved();
      syncToggleButtons();
      syncSavedPage();
      return;
    }

    const removeSavedBtn = e.target.closest("[data-remove-saved]");
    if (removeSavedBtn) {
      const id = removeSavedBtn.dataset.removeSaved;
      savedIds = savedIds.filter(item => item !== id);
      persistSaved();
      syncToggleButtons();
      syncSavedPage();
      showToast("Đã bỏ món này khỏi danh sách");
      return;
    }

    if (e.target.closest("#clear-saved-btn")) {
      savedIds = [];
      persistSaved();
      syncToggleButtons();
      syncSavedPage();
      showToast("Đã dọn sạch danh sách lưu");
    }
  });

  document.addEventListener("change", e => {
    if (e.target.id === "shop-sort") {
      const url = new URL(window.location.href);
      const sort = e.target.value;
      if (sort === "default") {
        url.searchParams.delete("sort");
      } else {
        url.searchParams.set("sort", sort);
      }
      window.location.href = url.pathname + url.search;
    }
  });
})();
