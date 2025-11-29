// Khởi tạo các biến
const filters = {
    category: null,
    color: null,
    size: null,
    price: 3000000
};

const colorBtns = document.querySelectorAll(".color");
const sizeBtns = document.querySelectorAll(".sizes button");
const categoryBtns = document.querySelectorAll(".sub-list li");
const resetBtn = document.getElementById("reset");
const priceRange = document.getElementById("priceRange");
const pagination = document.querySelector('.pagination'); // Lấy khối phân trang

// === 1. Accordion mở/đóng (Code này của bạn đã đúng) ===
document.querySelectorAll(".accordion-header").forEach(header => {
    header.addEventListener("click", () => {
        header.classList.toggle("active");
        const content = header.nextElementSibling;
        content.classList.toggle("open");
    });
});

// === 2. Bộ lọc danh mục (ĐÃ SỬA LẠI LOGIC) ===
categoryBtns.forEach(btn => {
    btn.addEventListener("click", () => {
        categoryBtns.forEach(b => b.classList.remove("active"));
        btn.classList.add("active");

        // Lấy text của sublist (ví dụ: "áo thun cho nam")
        filters.category = btn.textContent.trim().toLowerCase();
        applyFilters();
    });
});

// === 3. Màu (Code này của bạn đã đúng) ===
colorBtns.forEach(btn => {
    btn.addEventListener("click", () => {
        colorBtns.forEach(b => b.classList.remove("active"));
        btn.classList.add("active");
        filters.color = btn.classList[1];
        applyFilters();
    });
});

// === 4. Size (Code này của bạn đã đúng) ===
sizeBtns.forEach(btn => {
    btn.addEventListener("click", () => {
        sizeBtns.forEach(b => b.classList.remove("active"));
        btn.classList.add("active");
        filters.size = btn.textContent.trim();
        applyFilters();
    });
});

// === 5. Giá (Code này của bạn đã đúng) ===
if (priceRange) {
    priceRange.addEventListener("input", e => {
        filters.price = parseInt(e.target.value);
        applyFilters();
    });
}

// === 6. Reset (Đã thêm logic Ẩn/Hiện phân trang) ===
if (resetBtn) {
    resetBtn.addEventListener("click", () => {
        Object.keys(filters).forEach(k => filters[k] = k === "price" ? 3000000 : null);
        document.querySelectorAll(".active").forEach(el => el.classList.remove("active"));
        if (priceRange) priceRange.value = 3000000;

        // Hiện lại phân trang
        if (pagination) pagination.style.display = 'flex';

        applyFilters();
    });
}

// === 7. Hàm lọc (ĐÃ SỬA LẠI LOGIC LỌC CATEGORY) ===
function applyFilters() {

    // Ẩn phân trang đi khi đang lọc
    if (filters.category || filters.color || filters.size || (priceRange && filters.price < 3000000)) {
        if (pagination) pagination.style.display = 'none';
    }

    document.querySelectorAll(".product-card").forEach(prod => {
        // Lấy TÊN SẢN PHẨM (thay vì data-category)
        const productName = prod.querySelector('h4').textContent.trim().toLowerCase();

        const color = prod.dataset.color;
        const sizes = prod.dataset.size ? prod.dataset.size.split(" ") : [];
        const price = parseInt(prod.dataset.price);

        let visible = true;

        // So sánh filter text (ví dụ: "áo thun") với TÊN SẢN PHẨM (ví dụ: "áo thun cho nam")
        if (filters.category && !productName.includes(filters.category)) visible = false;

        if (filters.color && color !== filters.color) visible = false;
        if (filters.size && !sizes.includes(filters.size)) visible = false;
        if (priceRange && price > filters.price) visible = false;

        prod.classList.toggle("hide", !visible);
    });
}