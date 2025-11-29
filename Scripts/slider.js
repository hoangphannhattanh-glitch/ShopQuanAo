document.addEventListener('DOMContentLoaded', function () {

    const slider = document.querySelector('#main-slider');
    if (!slider) return;

    const list = slider.querySelector('.list');
    const items = slider.querySelectorAll('.item');
    const dots = document.querySelectorAll('.dots li');
    const prev = document.getElementById('prev');
    const next = document.getElementById('next');

    let index = 0;
    const total = items.length;

    // Cập nhật slide
    function updateSlider() {
        list.style.transform = `translateX(-${index * 100}%)`;

        // cập nhật dots
        const activeDot = document.querySelector('.dots li.active');
        if (activeDot) activeDot.classList.remove('active');
        dots[index].classList.add('active');
    }

    // Next slide
    next.addEventListener('click', () => {
        index = (index + 1) % total;
        updateSlider();
        resetAutoPlay();
    });

    // Prev slide
    prev.addEventListener('click', () => {
        index = (index - 1 + total) % total;
        updateSlider();
        resetAutoPlay();
    });

    // Click vào dot
    dots.forEach((dot, i) => {
        dot.addEventListener('click', () => {
            index = i;
            updateSlider();
            resetAutoPlay();
        });
    });

    // Auto slide
    let auto = setInterval(() => next.click(), 5000);

    function resetAutoPlay() {
        clearInterval(auto);
        auto = setInterval(() => next.click(), 5000);
    }

    // Khởi động lần đầu
    updateSlider();
});
