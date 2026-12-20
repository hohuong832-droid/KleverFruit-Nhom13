document.addEventListener('DOMContentLoaded', () => {
    const $ = id => document.getElementById(id);
    const $$ = sel => document.querySelectorAll(sel);
    const postForm = async (url, obj) => {
        const res = await fetch(url, { method: 'POST', headers: { 'Content-Type': 'application/x-www-form-urlencoded' }, body: new URLSearchParams(obj) });
        return res.json();
    };

    // 1. Giỏ hàng & Popup góc phải trên
    let popupTimer = null;
    const updateBadges = total => $$('.cart-count-sync, #cartCountBadge').forEach(b => b.textContent = total);
    const showPopup = data => {
        const box = $('kfCartPopup');
        if (!box || !data.productName) return;
        if ($('kfPopupImg')) $('kfPopupImg').src = data.imageUrl || '';
        if ($('kfPopupName')) $('kfPopupName').textContent = data.productName;
        if ($('kfPopupPrice')) $('kfPopupPrice').textContent = data.unitPrice || '';
        box.classList.remove('d-none');
        clearTimeout(popupTimer);
        popupTimer = setTimeout(() => box.classList.add('d-none'), 4000);
    };
    $('kfCartPopupClose')?.addEventListener('click', () => $('kfCartPopup')?.classList.add('d-none'));

    const addToCart = async (variantId, quantity = 1) => {
        const data = await postForm('/Cart/AddToCart', { variantId, quantity });
        if (data.success) { updateBadges(data.totalItems); showPopup(data); }
        return data;
    };
    const updateItemQty = async (variantId, quantity) => {
        const data = await postForm('/Cart/UpdateItemAjax', { variantId, quantity });
        if (data.success) updateBadges(data.totalItems);
        return data;
    };

    // 2. Bộ đếm số lượng (- 1 +) trên thẻ sản phẩm (delegated cho cả thẻ tải động theo tab)
    const toggleStepper = (box, show, val) => {
        const qtyWrap = box.querySelector('.kf-inline-qty'), qtyVal = box.querySelector('.kf-qty-val');
        (box.querySelector('.btn-quick-add') || box.querySelector('.btn-open-quickview'))?.classList.toggle('d-none', show);
        qtyWrap?.classList.toggle('d-none', !show);
        qtyWrap?.classList.toggle('d-flex', show);
        if (show && qtyVal) qtyVal.textContent = val;
    };
    document.addEventListener('click', async e => {
        const box = e.target.closest('.kf-card-action');
        if (!box) return;
        if (e.target.closest('.btn-quick-add')) {
            const d = await addToCart(box.dataset.variantId, 1);
            if (d.success) toggleStepper(box, true, d.itemQty || 1);
        } else if (e.target.closest('.btn-qty-plus')) {
            const d = await addToCart(box.dataset.variantId, 1);
            if (d.success && box.querySelector('.kf-qty-val')) box.querySelector('.kf-qty-val').textContent = d.itemQty;
        } else if (e.target.closest('.btn-qty-minus')) {
            const next = parseInt(box.querySelector('.kf-qty-val')?.textContent || '1') - 1;
            const d = await updateItemQty(box.dataset.variantId, next);
            if (d.success) toggleStepper(box, d.itemQty > 0, d.itemQty);
        }
    });

    // 3. Chọn quy cách trên trang Chi tiết sản phẩm
    const detailBtn = $('btnAddDetailCart');
    $$('.variant-btn').forEach(btn => btn.addEventListener('click', () => {
        $$('.variant-btn').forEach(b => b.classList.remove('active', 'kf-variant-active'));
        btn.classList.add('active', 'kf-variant-active');
        if ($('detailSalePrice')) $('detailSalePrice').textContent = btn.dataset.price;
        const disc = parseInt(btn.dataset.discount || '0');
        $('detailOriginalPrice')?.classList.toggle('d-none', disc <= 0);
        $('detailDiscountBadge')?.classList.toggle('d-none', disc <= 0);
        if (disc > 0) {
            if ($('detailOriginalPrice')) $('detailOriginalPrice').textContent = btn.dataset.original;
            if ($('detailDiscountBadge')) $('detailDiscountBadge').textContent = `-${disc}%`;
        }
        if (detailBtn) detailBtn.dataset.variantId = btn.dataset.variantId;
    }));
    detailBtn?.addEventListener('click', () => addToCart(detailBtn.dataset.variantId, parseInt($('detailQty')?.value || '1')));

    // 4. Sticky Header khi cuộn xuống (> 180px)
    const stickyHeader = $('kfStickyHeader');
    let lastY = window.scrollY;
    if (stickyHeader) {
        window.addEventListener('scroll', () => {
            const y = window.scrollY;
            stickyHeader.classList.toggle('kf-sticky-visible', y > 180 && y > lastY);
            lastY = y;
        }, { passive: true });
    }

    // 5. Viền xanh phương thức thanh toán + Lọc cửa hàng + Tìm kiếm nâng cao
    const syncPay = () => {
        $$('.kf-payment-option').forEach(l => l.classList.remove('kf-payment-selected'));
        $$('input[name="PaymentMethod"]:checked').forEach(r => r.closest('.kf-payment-option')?.classList.add('kf-payment-selected'));
    };
    $$('input[name="PaymentMethod"]').forEach(r => r.addEventListener('change', syncPay));
    syncPay();

    $('modalCityFilter')?.addEventListener('change', e => {
        const city = e.target.value, sel = $('modalStoreSelect');
        let first = null;
        Array.from(sel.options).forEach(o => {
            const ok = !city || o.dataset.city === city;
            o.hidden = !ok;
            if (ok && !first) first = o;
        });
        if (first) sel.value = first.value;
    });
    $('kfAdvSearchBtn')?.addEventListener('click', () => $('kfAdvSearchPanel')?.classList.toggle('d-none'));
    $('kfAdvClose')?.addEventListener('click', () => $('kfAdvSearchPanel')?.classList.add('d-none'));

    // 6. Chuyển ngôn ngữ VN <-> EN
    const i18n = {
        vi: { search_placeholder: 'Bạn đang tìm kiếm gì?', adv_search: 'Tìm kiếm nâng cao', filter_cat: 'Chủng loại', filter_origin: 'Xuất xứ', filter_price: 'Lọc giá', all: 'Tất cả', any_price: 'Mọi mức giá', search_btn: 'Tìm kiếm', account_of: 'Tài khoản của', admin_panel: 'Trang Quản Trị', my_orders: 'Đơn hàng của tôi', logout: 'Đăng xuất', login: 'Đăng nhập', register: 'Đăng ký', cart: 'Giỏ hàng', promise_48h: 'Công ty đầu tiên và duy nhất tại Việt Nam hoàn tiền và đổi trả hàng <strong>KHÔNG LÝ DO</strong> trong vòng 48h', deliver_or_pickup: 'Giao hoặc đến lấy tại', nav_tet: 'QUÀ TẶNG DOANH NGHIỆP TẾT 2027', nav_gift: 'QUÀ TẶNG TRÁI CÂY', nav_products: 'SẢN PHẨM', nav_daily: 'TRÁI CÂY TƯƠI HÀNG NGÀY', nav_about: 'KHÁM PHÁ KLEVER', nav_stores: 'HỆ THỐNG CỬA HÀNG', all_gifts: 'Xem tất cả Quà tặng trái cây', all_products: 'Tất cả sản phẩm', city_hn: 'THÀNH PHỐ HÀ NỘI', city_hcm: 'THÀNH PHỐ HỒ CHÍ MINH', section_bestseller: 'SẢN PHẨM BÁN CHẠY NHẤT', section_gift: 'QUÀ TẶNG TRÁI CÂY CAO CẤP', buy_btn: 'CHỌN MUA', soldout_btn: 'HẾT HÀNG', added_success: 'Đã thêm vào giỏ hàng thành công!', contact: 'Liên hệ', chat_title: 'Trợ lý Klever Fruit', chat_sub: 'Hỗ trợ tư vấn & giải đáp 24/7', chat_welcome: 'Xin chào! 👋 Mình là trợ lý <b>Klever Fruit</b>. Bạn cần tư vấn trái cây nhập khẩu, giỏ quà tặng hay thanh toán QR?', chat_placeholder: 'Nhập câu hỏi của bạn...', choose_store: 'Chọn khu vực & cửa hàng gần bạn', city_label: 'Tỉnh / Thành phố', store_label: 'Chọn cửa hàng', confirm_store: 'Xác nhận cửa hàng' },
        en: { search_placeholder: 'What are you looking for?', adv_search: 'Advanced Search', filter_cat: 'Category', filter_origin: 'Origin', filter_price: 'Price Range', all: 'All', any_price: 'Any price', search_btn: 'Search', account_of: 'Account of', admin_panel: 'Admin Dashboard', my_orders: 'My Orders', logout: 'Sign Out', login: 'Sign In', register: 'Sign Up', cart: 'Cart', promise_48h: 'The first and only company in Vietnam offering <strong>NO-QUESTIONS-ASKED</strong> refunds &amp; exchanges within 48h', deliver_or_pickup: 'Deliver or pick up at', nav_tet: 'CORPORATE TET GIFTS 2027', nav_gift: 'FRUIT GIFTS', nav_products: 'PRODUCTS', nav_daily: 'DAILY FRESH FRUITS', nav_about: 'DISCOVER KLEVER', nav_stores: 'STORE LOCATOR', all_gifts: 'View all Fruit Gifts', all_products: 'All Products', city_hn: 'HANOI CITY', city_hcm: 'HO CHI MINH CITY', section_bestseller: 'BEST SELLING PRODUCTS', section_gift: 'PREMIUM FRUIT GIFT BASKETS', buy_btn: 'ADD TO CART', soldout_btn: 'SOLD OUT', added_success: 'Added to cart successfully!', contact: 'Contact', chat_title: 'Klever Fruit Assistant', chat_sub: '24/7 Shopping & Gift Support', chat_welcome: 'Hello! 👋 I am the <b>Klever Fruit</b> assistant. Need help with imported fruits, gift baskets, or QR payment?', chat_placeholder: 'Type your question...', choose_store: 'Select your nearest store', city_label: 'City / Province', store_label: 'Select store', confirm_store: 'Confirm store' }
    };
    const originEn = { 'ÚC': 'AUSTRALIA', 'MỸ': 'USA', 'HÀN QUỐC': 'SOUTH KOREA', 'NHẬT BẢN': 'JAPAN', 'NEW ZEALAND': 'NEW ZEALAND', 'VIỆT NAM': 'VIETNAM', 'NHẬP KHẨU': 'IMPORTED' };
    const applyLang = lang => {
        const d = i18n[lang] || i18n.vi;
        document.documentElement.lang = lang;
        localStorage.setItem('kf_lang', lang);
        $$('[data-i18n]').forEach(el => { if (d[el.dataset.i18n]) el.textContent = d[el.dataset.i18n]; });
        $$('[data-i18n-html]').forEach(el => { if (d[el.dataset.i18nHtml]) el.innerHTML = d[el.dataset.i18nHtml]; });
        $$('[data-i18n-placeholder]').forEach(el => { if (d[el.dataset.i18nPlaceholder]) el.placeholder = d[el.dataset.i18nPlaceholder]; });
        $$('[data-i18n-origin]').forEach(el => el.textContent = lang === 'en' ? (originEn[el.dataset.i18nOrigin] || el.dataset.i18nOrigin) : el.dataset.i18nOrigin);
        $$('.kf-flag-btn').forEach(b => b.classList.toggle('kf-flag-active', b.dataset.lang === lang));
    };
    $$('.kf-flag-btn').forEach(b => b.addEventListener('click', () => applyLang(b.dataset.lang)));
    applyLang(localStorage.getItem('kf_lang') || 'vi');

    // 7. Chatbot AI nổi góc phải dưới
    const chatBox = $('kfChatBox'), msgList = $('kfChatMessages'), chatInput = $('kfChatInput');
    if ($('kfChatToggle') && chatBox) {
        $('kfChatToggle').addEventListener('click', () => {
            chatBox.classList.toggle('d-none');
            $('kfHereBadge')?.classList.add('d-none');
            if (!chatBox.classList.contains('d-none')) chatInput?.focus();
        });
        $('kfChatClose')?.addEventListener('click', () => chatBox.classList.add('d-none'));
        $('kfChatReset')?.addEventListener('click', async () => {
            await fetch('/Chat/Reset', { method: 'POST' }).catch(() => {});
            msgList.innerHTML = '<div class="kf-msg-bot">Đã làm mới hội thoại! 👋 Bạn cần Klever Fruit tư vấn gì tiếp theo?</div>';
        });

        const sendChat = async text => {
            if (!text.trim()) return;
            const addBubble = (cls, html, isText = false) => {
                const el = document.createElement('div');
                el.className = cls;
                isText ? (el.textContent = html) : (el.innerHTML = html);
                msgList.appendChild(el);
                msgList.scrollTop = msgList.scrollHeight;
                return el;
            };
            addBubble('kf-msg-user', text, true);
            const typing = addBubble('kf-msg-bot text-muted fst-italic', 'Đang suy nghĩ...', true);
            try {
                const res = await fetch('/Chat/Ask', { method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify({ message: text }) });
                const data = await res.json();
                typing.remove();
                addBubble('kf-msg-bot', data.reply || 'Xin lỗi, mình chưa hiểu câu hỏi này.');
                if (data.products?.length) {
                    const wrap = document.createElement('div');
                    wrap.className = 'd-flex flex-column gap-2 my-1';
                    wrap.innerHTML = data.products.map(p => `
                        <div class="kf-chat-pcard d-flex align-items-center gap-2 p-2 bg-white border rounded-3 shadow-sm">
                            <img src="${p.imageUrl}" alt="" style="width:48px;height:48px;object-fit:cover;border-radius:6px;flex-shrink:0;" />
                            <div class="flex-grow-1 min-w-0">
                                <div class="fw-semibold text-truncate" style="font-size:12px;">${p.name}</div>
                                <div class="text-danger fw-bold" style="font-size:12px;">${p.priceText}</div>
                            </div>
                            <div class="d-flex flex-column gap-1 flex-shrink-0">
                                <a href="/Product/Details/${p.id}" class="btn btn-outline-secondary py-0 px-2" style="font-size:11px;">Xem</a>
                                ${p.defaultVariantId ? `<button type="button" class="btn kf-btn-purple py-0 px-2 kf-chat-add" data-vid="${p.defaultVariantId}" style="font-size:11px;">+ Giỏ</button>` : ''}
                            </div>
                        </div>`).join('');
                    msgList.appendChild(wrap);
                    wrap.querySelectorAll('.kf-chat-add').forEach(btn => btn.addEventListener('click', async () => {
                        const d = await addToCart(btn.dataset.vid, 1);
                        if (d.success) { btn.textContent = '✓ Đã thêm'; btn.disabled = true; }
                    }));
                }
                msgList.scrollTop = msgList.scrollHeight;
            } catch {
                typing.remove();
                addBubble('kf-msg-bot text-danger', 'Không kết nối được tới máy chủ tư vấn.', true);
            }
        };
        $('kfChatForm')?.addEventListener('submit', e => { e.preventDefault(); const t = chatInput.value; chatInput.value = ''; sendChat(t); });
        $$('.kf-quick-q').forEach(b => b.addEventListener('click', () => sendChat(b.textContent)));
    }

    // 8. Hero Slider: di chuột tự chuyển slide + hover dấu chấm
    const heroEl = $('kfHeroCarousel');
    if (heroEl && typeof bootstrap !== 'undefined') {
        const car = bootstrap.Carousel.getOrCreateInstance(heroEl, { interval: 3500, pause: false, ride: 'carousel' });
        let t = null;
        heroEl.addEventListener('mouseenter', () => { car.next(); clearInterval(t); t = setInterval(() => car.next(), 2200); });
        heroEl.addEventListener('mouseleave', () => { clearInterval(t); t = null; });
        heroEl.querySelectorAll('.kf-hero-dots [data-bs-slide-to]').forEach(d => d.addEventListener('mouseenter', () => car.to(parseInt(d.dataset.bsSlideTo || '0'))));
    }

    // 9. Quick View Modal khi bấm CHỌN MUA
    const qvEl = $('kfQuickViewModal');
    if (qvEl && typeof bootstrap !== 'undefined') {
        const qvModal = bootstrap.Modal.getOrCreateInstance(qvEl);
        let selectedVid = null, activeCard = null;
        const selectVar = (v, btn) => {
            selectedVid = v.id;
            $('qvVariants').querySelectorAll('.kf-qv-variant-btn').forEach(b => b.classList.remove('active'));
            btn?.classList.add('active');
            $('qvSku').textContent = v.sku;
            $('qvStock').textContent = v.stockQuantity > 0 ? 'Còn hàng' : 'Hết hàng';
            $('qvPrice').textContent = v.effectivePrice;
            const hasDisc = v.discountPercent > 0;
            ['qvOldPrice', 'qvDiscountTag', 'qvDiscountPill'].forEach(id => $(id)?.classList.toggle('d-none', !hasDisc));
            if (hasDisc) {
                $('qvOldPrice').textContent = v.originalPrice;
                $('qvDiscountTag').textContent = `-${v.discountPercent}%`;
                $('qvDiscountPill').textContent = `-Giảm giá ${v.discountPercent}%`;
            }
        };

        document.addEventListener('click', async e => {
            const btn = e.target.closest('.btn-open-quickview');
            if (!btn) return;
            activeCard = btn.closest('.kf-card-action');
            const res = await fetch(`/Product/QuickView/${btn.dataset.productId}`);
            if (!res.ok) return;
            const d = await res.json();
            $('qvTitle').textContent = d.name; $('qvOrigin').textContent = d.originName;
            $('qvMainImg').src = $('qvThumb1').src = $('qvThumb2').src = d.imageUrl;
            $('qvDetailsLink').href = d.detailsUrl; $('qvQtyInput').value = 1;
            $('qvVariants').innerHTML = '';
            (d.variants || []).forEach((v, i) => {
                const vb = document.createElement('button');
                vb.type = 'button'; vb.className = 'kf-qv-variant-btn'; vb.textContent = v.weightOrSize;
                vb.addEventListener('click', () => selectVar(v, vb));
                $('qvVariants').appendChild(vb);
                if (i === 0) selectVar(v, vb);
            });
            qvModal.show();
        });

        $('qvQtyMinus')?.addEventListener('click', () => $('qvQtyInput').value = Math.max(1, parseInt($('qvQtyInput').value || '1') - 1));
        $('qvQtyPlus')?.addEventListener('click', () => $('qvQtyInput').value = parseInt($('qvQtyInput').value || '1') + 1);
        $('qvCopyLink')?.addEventListener('click', () => { navigator.clipboard?.writeText(location.origin + $('qvDetailsLink').getAttribute('href')); $('qvCopyLink').title = 'Đã sao chép!'; });
        $('qvAddToCartBtn')?.addEventListener('click', async () => {
            if (!selectedVid) return;
            const qty = Math.max(1, parseInt($('qvQtyInput').value || '1'));
            const d = await addToCart(selectedVid, qty);
            if (!d.success) return;
            qvModal.hide();
            if (activeCard) {
                activeCard.dataset.variantId = selectedVid;
                activeCard.querySelector('.btn-open-quickview')?.classList.add('d-none');
                const w = activeCard.querySelector('.kf-inline-qty');
                w?.classList.remove('d-none'); w?.classList.add('d-flex');
                if (activeCard.querySelector('.kf-qty-val')) activeCard.querySelector('.kf-qty-val').textContent = d.itemQty || qty;
            }
        });
    }

    // 10. Sao chép Voucher (Giỏ hàng) & Tương tác trang Checkout
    $$('.kf-copy-voucher-btn').forEach(btn => btn.addEventListener('click', () => {
        navigator.clipboard?.writeText(btn.dataset.code || '');
        const old = btn.textContent; btn.textContent = 'ĐÃ SAO CHÉP'; btn.style.background = '#198754';
        setTimeout(() => { btn.textContent = old; btn.style.background = ''; }, 2000);
    }));

    $$('.kf-co-tab').forEach(tab => tab.addEventListener('click', () => {
        $$('.kf-co-tab').forEach(t => t.classList.remove('active'));
        tab.classList.add('active');
        const m = tab.dataset.method, addr = $('coAddressInput');
        if ($('hdnDeliveryMethod')) $('hdnDeliveryMethod').value = m;
        $('coDeliveryFields')?.classList.toggle('d-none', m === 'Pickup');
        if (m === 'Pickup' && addr && !addr.value) addr.value = 'Nhận tại cửa hàng';
        else if (m !== 'Pickup' && addr?.value === 'Nhận tại cửa hàng') addr.value = '';
    }));
    $('btnToggleVat')?.addEventListener('click', () => $('vatBox')?.classList.toggle('d-none'));
    $('btnShowVouchers')?.addEventListener('click', () => $('coVoucherList')?.classList.toggle('d-none'));

    const applyCoupon = async code => {
        const key = (code || '').trim().toUpperCase(), msg = $('coCouponMsg');
        if (!key) return;
        try {
            const d = await postForm('/Cart/ValidateVoucher', { code: key });
            if ($('hdnVoucherCode')) $('hdnVoucherCode').value = d.success ? d.code : '';
            $('coDiscountRow')?.classList.toggle('d-none', !d.success);
            if (d.success) {
                if ($('coDiscountAmt')) $('coDiscountAmt').textContent = d.discountFormatted;
                if ($('coGrandTotal')) $('coGrandTotal').textContent = d.finalTotalFormatted;
            }
            if (msg) { msg.className = `small mt-2 ${d.success ? 'text-success fw-medium' : 'text-danger'}`; msg.textContent = d.message || 'Mã khuyến mãi không hợp lệ.'; }
        } catch {
            if (msg) { msg.className = 'small mt-2 text-danger'; msg.textContent = 'Không thể kiểm tra mã giảm giá lúc này.'; }
        }
    };
    $$('.co-pick-code').forEach(b => b.addEventListener('click', () => { if ($('coCouponInput')) $('coCouponInput').value = b.dataset.code; applyCoupon(b.dataset.code); }));
    $('btnApplyCoupon')?.addEventListener('click', () => applyCoupon($('coCouponInput')?.value));

    // 11. Popup chọn khu vực Hà Nội / TP.HCM: hover đổi nền mượt
    const layers = $$('.kf-region-bg-layer');
    $$('.kf-region-box[data-bg-target]').forEach(btn => {
        btn.addEventListener('mouseenter', () => layers.forEach(l => l.classList.toggle('active', l.id === btn.dataset.bgTarget)));
        btn.addEventListener('mouseleave', () => layers.forEach(l => l.classList.toggle('active', l.id === 'kfBgDefault')));
    });

    // 12. Menu Liên hệ (Messenger / Hotline / Zalo / Góp ý) & Form Góp ý
    const cMenu = $('kfContactMenu'), cIcon = $('kfContactIcon'), cLbl = $('kfContactLabel');
    const toggleContact = open => {
        if (!cMenu) return;
        const show = open ?? cMenu.classList.contains('d-none');
        cMenu.classList.toggle('d-none', !show);
        if (cIcon) cIcon.className = show ? 'bi bi-x-lg fs-5' : 'bi bi-chat-dots-fill fs-5';
        if (cLbl) cLbl.classList.toggle('d-none', show);
    };
    $('kfContactToggle')?.addEventListener('click', () => toggleContact());
    $('kfContactMenuClose')?.addEventListener('click', () => toggleContact(false));
    $('kfOpenFeedback')?.addEventListener('click', () => {
        toggleContact(false);
        if ($('kfFeedbackModal') && typeof bootstrap !== 'undefined')
            bootstrap.Modal.getOrCreateInstance($('kfFeedbackModal')).show();
    });
    $('kfFeedbackForm')?.addEventListener('submit', async e => {
        e.preventDefault();
        const form = e.target, msgEl = $('kfFeedbackMsg'), btn = $('kfFeedbackSubmit');
        btn.disabled = true; btn.textContent = 'ĐANG GỬI...';
        try {
            const d = await postForm('/Home/SendFeedback', Object.fromEntries(new FormData(form)));
            msgEl.className = `small mb-2 fw-medium ${d.success ? 'text-success' : 'text-danger'}`;
            msgEl.textContent = d.message;
            if (d.success) { form.reset(); setTimeout(() => bootstrap.Modal.getInstance($('kfFeedbackModal'))?.hide(), 1400); }
        } catch {
            msgEl.className = 'small mb-2 text-danger'; msgEl.textContent = 'Không thể gửi góp ý lúc này.';
        } finally { btn.disabled = false; btn.textContent = 'GỬI CHO CHÚNG TÔI'; }
    });

    // 13. Chuyển tab lọc sản phẩm thật ngay tại trang chủ + Mũi tên trượt ngang
    $$('.kf-cat-tabs[data-tab-grid]').forEach(bar => {
        const grid = document.querySelector(bar.dataset.tabGrid);
        const viewAll = document.querySelector(bar.dataset.viewall);
        const section = bar.dataset.section || 'product';
        if (!grid) return;
        bar.querySelectorAll('.kf-cat-tab').forEach(tab => tab.addEventListener('click', async () => {
            bar.querySelectorAll('.kf-cat-tab').forEach(t => t.classList.remove('active'));
            tab.classList.add('active');
            if (viewAll) { viewAll.textContent = `Xem tất cả ${tab.dataset.label}`; viewAll.href = tab.dataset.url || '/Product'; }
            grid.style.opacity = '0.55';
            try {
                const res = await fetch(`/Home/TabProducts?section=${encodeURIComponent(section)}&filter=${encodeURIComponent(tab.dataset.filter || '')}`);
                if (res.ok) grid.innerHTML = await res.text();
            } finally { grid.style.opacity = ''; }
        }));
    });

    $$('.kf-sec-arrow[data-slide-row]').forEach(btn => btn.addEventListener('click', () => {
        const row = document.querySelector(btn.dataset.slideRow);
        if (!row || row.children.length < 2) return;
        if (btn.dataset.dir === 'next') row.appendChild(row.firstElementChild);
        else row.prepend(row.lastElementChild);
        Array.from(row.children).forEach(c => { c.classList.remove('kf-tab-anim'); void c.offsetWidth; c.classList.add('kf-tab-anim'); });
    }));
});
