document.addEventListener('DOMContentLoaded', function () {

    // CHỌN ĐÚNG SLIDER CỦA BẠN
    const slider = document.querySelector('#torano-slider');
    const list = slider.querySelector('.list');
    const items = slider.querySelectorAll('.item');
    const dots = slider.querySelectorAll('.dots li');
    const prev = document.getElementById('prev');
    const next = document.getElementById('next');

    let index = 0;
    const total = items.length;

    // Hàm cập nhật slider
    function updateSlider() {
        list.style.transform = `translateX(-${index * 100}%)`;

        // Cập nhật dots
        slider.querySelector('.dots li.active').classList.remove('active');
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

    // Auto play
    let auto = setInterval(() => {
        next.click();
    }, 5000);

    function resetAutoPlay() {
        clearInterval(auto);
        auto = setInterval(() => next.click(), 5000);
    }
});
