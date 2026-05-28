/* ============================================================
   SALARY MANAGEMENT APP — site.js
   Tách riêng JS, không inline HTML
   ============================================================ */

'use strict';

/* ============================================================
   1. THEME MANAGER — Dark / Light Toggle
   ============================================================ */
const ThemeManager = (() => {
    const STORAGE_KEY = 'salary-app-theme';
    const DARK = 'dark';
    const LIGHT = 'light';

    function getStored() {
        return localStorage.getItem(STORAGE_KEY) || LIGHT;
    }

    function apply(theme) {
        document.documentElement.setAttribute('data-theme', theme);
        localStorage.setItem(STORAGE_KEY, theme);

        const btn = document.getElementById('themeToggle');
        if (btn) {
            btn.setAttribute('aria-label', theme === DARK ? 'Chuyển sang giao diện sáng' : 'Chuyển sang giao diện tối');
            btn.setAttribute('title', theme === DARK ? 'Giao diện sáng' : 'Giao diện tối');
        }
    }

    function toggle() {
        const current = document.documentElement.getAttribute('data-theme') || LIGHT;
        apply(current === DARK ? LIGHT : DARK);
    }

    function init() {
        apply(getStored());
        const btn = document.getElementById('themeToggle');
        if (btn) btn.addEventListener('click', toggle);
    }

    return { init, toggle, apply };
})();


/* ============================================================
   2. SIDEBAR MANAGER — Active link, mobile toggle
   ============================================================ */
const SidebarManager = (() => {
    function setActiveLink() {
        const path = window.location.pathname.toLowerCase();
        document.querySelectorAll('.nav-link').forEach(link => {
            const href = link.getAttribute('href')?.toLowerCase() || '';
            link.classList.remove('active');

            // Trang chủ
            if (href === '/' && (path === '/' || path === '/home' || path === '/home/index')) {
                link.classList.add('active');
            }
            // Các trang khác — khớp theo segment đầu
            else if (href !== '/' && href.length > 1 && path.startsWith(href)) {
                link.classList.add('active');
            }
        });
    }

    function initMobileToggle() {
        const toggle = document.getElementById('sidebarToggle');
        const sidebar = document.querySelector('.sidebar');
        const overlay = document.getElementById('sidebarOverlay');

        if (!toggle || !sidebar) return;

        toggle.addEventListener('click', () => {
            sidebar.classList.toggle('open');
            overlay?.classList.toggle('show');
        });

        overlay?.addEventListener('click', () => {
            sidebar.classList.remove('open');
            overlay.classList.remove('show');
        });
    }

    function init() {
        setActiveLink();
        initMobileToggle();
    }

    return { init };
})();


/* ============================================================
   3. TOAST NOTIFICATION SYSTEM
   ============================================================ */
const Toast = (() => {
    const ICONS = {
        success: '✅',
        error:   '❌',
        warning: '⚠️',
        info:    'ℹ️',
    };

    function getContainer() {
        let container = document.getElementById('toastContainer');
        if (!container) {
            container = document.createElement('div');
            container.id = 'toastContainer';
            container.className = 'toast-container';
            document.body.appendChild(container);
        }
        return container;
    }

    function show(message, type = 'info', duration = 3500) {
        const container = getContainer();

        const toast = document.createElement('div');
        toast.className = `toast ${type} fade-in-up`;
        toast.innerHTML = `
            <span style="font-size:18px">${ICONS[type] || ICONS.info}</span>
            <span style="flex:1">${message}</span>
            <button onclick="this.parentElement.remove()" style="
                background:none;border:none;cursor:pointer;
                color:var(--text-muted);font-size:16px;padding:0 0 0 8px;
                line-height:1;
            ">×</button>
        `;

        container.appendChild(toast);

        setTimeout(() => {
            toast.style.opacity = '0';
            toast.style.transform = 'translateX(20px)';
            toast.style.transition = 'all 0.3s ease';
            setTimeout(() => toast.remove(), 300);
        }, duration);
    }

    return {
        success: (msg, dur) => show(msg, 'success', dur),
        error:   (msg, dur) => show(msg, 'error',   dur),
        warning: (msg, dur) => show(msg, 'warning', dur),
        info:    (msg, dur) => show(msg, 'info',    dur),
    };
})();


/* ============================================================
   4. CONFIRM DIALOG — Thay thế confirm() mặc định của browser
   ============================================================ */
const Dialog = (() => {
    function confirm(message, onConfirm, options = {}) {
        const {
            title       = 'Xác nhận',
            confirmText = 'Xác nhận',
            cancelText  = 'Huỷ',
            type        = 'danger',
        } = options;

        // Xoá dialog cũ nếu có
        document.getElementById('appDialog')?.remove();

        const overlay = document.createElement('div');
        overlay.id = 'appDialog';
        overlay.style.cssText = `
            position:fixed;inset:0;background:rgba(0,0,0,0.5);
            z-index:9998;display:flex;align-items:center;
            justify-content:center;padding:16px;
            animation:fadeIn 0.2s ease;
        `;

        const btnColor = type === 'danger' ? 'var(--danger)' : 'var(--primary)';

        overlay.innerHTML = `
            <div style="
                background:var(--bg-card);border-radius:var(--border-radius-lg);
                padding:28px;max-width:400px;width:100%;
                box-shadow:var(--shadow-lg);
                animation:fadeInUp 0.25s ease;
            ">
                <h3 style="font-size:17px;font-weight:700;color:var(--text-primary);margin-bottom:10px">${title}</h3>
                <p style="font-size:14px;color:var(--text-secondary);line-height:1.6;margin-bottom:24px">${message}</p>
                <div style="display:flex;gap:10px;justify-content:flex-end">
                    <button id="dialogCancel" style="
                        padding:9px 18px;border-radius:8px;border:1px solid var(--border);
                        background:transparent;color:var(--text-secondary);
                        font-family:inherit;font-size:14px;font-weight:600;cursor:pointer;
                    ">${cancelText}</button>
                    <button id="dialogConfirm" style="
                        padding:9px 18px;border-radius:8px;border:none;
                        background:${btnColor};color:white;
                        font-family:inherit;font-size:14px;font-weight:600;cursor:pointer;
                    ">${confirmText}</button>
                </div>
            </div>
        `;

        document.body.appendChild(overlay);

        document.getElementById('dialogConfirm').addEventListener('click', () => {
            overlay.remove();
            onConfirm?.();
        });

        document.getElementById('dialogCancel').addEventListener('click', () => overlay.remove());
        overlay.addEventListener('click', e => { if (e.target === overlay) overlay.remove(); });
    }

    return { confirm };
})();


/* ============================================================
   5. ANIMATION ON SCROLL — Fade in các card khi vào viewport
   ============================================================ */
const AnimationObserver = (() => {
    function init() {
        if (!('IntersectionObserver' in window)) return;

        const observer = new IntersectionObserver((entries) => {
            entries.forEach((entry, i) => {
                if (entry.isIntersecting) {
                    entry.target.style.animationDelay = `${i * 0.05}s`;
                    entry.target.classList.add('fade-in-up');
                    observer.unobserve(entry.target);
                }
            });
        }, { threshold: 0.1 });

        document.querySelectorAll('.stat-card, .card').forEach(el => {
            el.style.opacity = '0';
            observer.observe(el);
        });

        // Sau khi animate xong thì reset opacity để không bị stuck
        document.querySelectorAll('.stat-card, .card').forEach(el => {
            el.addEventListener('animationend', () => {
                el.style.opacity = '';
            }, { once: true });
        });
    }

    return { init };
})();


/* ============================================================
   6. TABLE UTILITIES — Tìm kiếm client-side, sort
   ============================================================ */
const TableUtils = (() => {
    function initSearch(inputId, tableId) {
        const input = document.getElementById(inputId);
        const table = document.getElementById(tableId);
        if (!input || !table) return;

        input.addEventListener('input', () => {
            const keyword = input.value.toLowerCase().trim();
            const rows = table.querySelectorAll('tbody tr');
            let found = 0;

            rows.forEach(row => {
                const text = row.textContent.toLowerCase();
                const match = text.includes(keyword);
                row.style.display = match ? '' : 'none';
                if (match) found++;
            });

            // Hiển thị empty state nếu không tìm thấy
            let emptyRow = table.querySelector('.empty-search-row');
            if (found === 0) {
                if (!emptyRow) {
                    const cols = table.querySelector('thead tr')?.children.length || 1;
                    emptyRow = document.createElement('tr');
                    emptyRow.className = 'empty-search-row';
                    emptyRow.innerHTML = `
                        <td colspan="${cols}" style="text-align:center;padding:40px;color:var(--text-muted)">
                            <div style="font-size:32px;margin-bottom:8px">🔍</div>
                            <div style="font-weight:600">Không tìm thấy kết quả</div>
                            <div style="font-size:13px;margin-top:4px">Thử từ khoá khác</div>
                        </td>
                    `;
                    table.querySelector('tbody').appendChild(emptyRow);
                }
                emptyRow.style.display = '';
            } else if (emptyRow) {
                emptyRow.style.display = 'none';
            }
        });
    }

    return { initSearch };
})();


/* ============================================================
   7. NUMBER FORMATTER — Format tiền tệ VNĐ
   ============================================================ */
const Formatter = (() => {
    function currency(value) {
        if (isNaN(value)) return '0 ₫';
        return new Intl.NumberFormat('vi-VN', {
            style: 'currency',
            currency: 'VND',
            maximumFractionDigits: 0,
        }).format(value);
    }

    function number(value) {
        return new Intl.NumberFormat('vi-VN').format(value);
    }

    // Tự động format tất cả element có class .fmt-currency
    function autoFormat() {
        document.querySelectorAll('.fmt-currency').forEach(el => {
            const raw = parseFloat(el.dataset.value || el.textContent.replace(/\D/g, ''));
            if (!isNaN(raw)) el.textContent = currency(raw);
        });
    }

    return { currency, number, autoFormat };
})();


/* ============================================================
   8. DELETE CONFIRM — Gắn confirm vào các nút xoá
   ============================================================ */
function initDeleteButtons() {
    document.querySelectorAll('[data-confirm-delete]').forEach(btn => {
        btn.addEventListener('click', function (e) {
            e.preventDefault();
            const name   = this.dataset.confirmDelete || 'mục này';
            const formId = this.dataset.formId;
            const href   = this.getAttribute('href');

            Dialog.confirm(
                `Bạn có chắc muốn xoá <strong>${name}</strong>? Hành động này không thể hoàn tác.`,
                () => {
                    if (formId) {
                        document.getElementById(formId)?.submit();
                    } else if (href) {
                        window.location.href = href;
                    }
                },
                { title: 'Xoá xác nhận', confirmText: 'Xoá', type: 'danger' }
            );
        });
    });
}


/* ============================================================
   9. AUTO-DISMISS ALERTS — Tự ẩn các alert TempData sau 4s
   ============================================================ */
function initAlerts() {
    document.querySelectorAll('.alert-auto-dismiss').forEach(alert => {
        setTimeout(() => {
            alert.style.transition = 'all 0.4s ease';
            alert.style.opacity = '0';
            alert.style.transform = 'translateY(-8px)';
            setTimeout(() => alert.remove(), 400);
        }, 4000);
    });
}


/* ============================================================
   10. TOOLTIPS — Simple tooltip khi hover
   ============================================================ */
function initTooltips() {
    document.querySelectorAll('[data-tooltip]').forEach(el => {
        let tip;

        el.addEventListener('mouseenter', () => {
            tip = document.createElement('div');
            tip.textContent = el.dataset.tooltip;
            tip.style.cssText = `
                position:fixed;background:var(--text-primary);color:var(--bg-card);
                padding:5px 10px;border-radius:6px;font-size:12px;font-weight:500;
                pointer-events:none;z-index:9999;white-space:nowrap;
                animation:fadeIn 0.15s ease;
            `;
            document.body.appendChild(tip);

            const rect = el.getBoundingClientRect();
            tip.style.top  = `${rect.top - tip.offsetHeight - 8}px`;
            tip.style.left = `${rect.left + rect.width / 2 - tip.offsetWidth / 2}px`;
        });

        el.addEventListener('mouseleave', () => tip?.remove());
    });
}


/* ============================================================
   INIT — Khởi chạy khi DOM sẵn sàng
   ============================================================ */
document.addEventListener('DOMContentLoaded', () => {
    ThemeManager.init();
    SidebarManager.init();
    AnimationObserver.init();
    Formatter.autoFormat();
    initDeleteButtons();
    initAlerts();
    initTooltips();
});

/* Export để dùng ở các trang khác nếu cần */
window.App = {
    Toast,
    Dialog,
    TableUtils,
    Formatter,
    ThemeManager,
};

/* ============================================================
   THÊM VÀO CUỐI site.js
   COLLAPSIBLE SIDEBAR MANAGER
   ============================================================ */

const SidebarCollapse = (() => {
    const STORAGE_KEY = 'salary-sidebar-collapsed';

    function isCollapsed() {
        return localStorage.getItem(STORAGE_KEY) === 'true';
    }

    function apply(collapsed) {
        const sidebar = document.querySelector('.sidebar');
        const mainContent = document.querySelector('.main-content');
        if (!sidebar) return;

        if (collapsed) {
            sidebar.classList.add('collapsed');
        } else {
            sidebar.classList.remove('collapsed');
        }

        localStorage.setItem(STORAGE_KEY, collapsed);
    }

    function toggle() {
        apply(!document.querySelector('.sidebar')?.classList.contains('collapsed'));
    }

    function init() {
        // Khôi phục trạng thái đã lưu
        apply(isCollapsed());

        // Gắn sự kiện nút collapse
        const btn = document.getElementById('sidebarCollapseBtn');
        if (btn) btn.addEventListener('click', toggle);
    }

    return { init, toggle };
})();

// Dropdown menu toggle
const DropdownManager = (() => {
    function init() {
        document.querySelectorAll('[data-dropdown]').forEach(trigger => {
            trigger.addEventListener('click', (e) => {
                e.stopPropagation();
                const targetId = trigger.dataset.dropdown;
                const menu = document.getElementById(targetId);
                if (!menu) return;

                // Đóng tất cả dropdown khác
                document.querySelectorAll('.dropdown-menu.show').forEach(m => {
                    if (m !== menu) m.classList.remove('show');
                });

                menu.classList.toggle('show');
            });
        });

        // Click outside để đóng
        document.addEventListener('click', () => {
            document.querySelectorAll('.dropdown-menu.show').forEach(m => m.classList.remove('show'));
        });
    }

    return { init };
})();

// Thêm vào cuối DOMContentLoaded (hoặc gọi thủ công sau DOMContentLoaded)
document.addEventListener('DOMContentLoaded', () => {
    SidebarCollapse.init();
    DropdownManager.init();
});

// Export bổ sung
window.App = {
    ...window.App,
    SidebarCollapse,
    DropdownManager,
};