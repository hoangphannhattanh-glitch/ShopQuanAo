document.addEventListener('DOMContentLoaded', function () {
    // --- LOGIC SLIDER DANH MỤC ---
    const track = document.getElementById('cateTrack');
    const btnPrev = document.getElementById('catePrev');
    const btnNext = document.getElementById('cateNext');

    if (track && btnPrev && btnNext) {
        const itemWidth = 300; // 280px width + 20px gap
        let currentPosition = 0;

        // Bấm Next (Qua phải)
        btnNext.addEventListener('click', function () {
            // Tính toán xem trượt tối đa là bao nhiêu
            const maxScroll = track.scrollWidth - track.parentElement.clientWidth;

            if (currentPosition < maxScroll) {
                currentPosition += itemWidth;
                track.style.transform = `translateX(-${currentPosition}px)`;
            }
        });

        // Bấm Prev (Qua trái)
        btnPrev.addEventListener('click', function () {
            if (currentPosition > 0) {
                currentPosition -= itemWidth;
                track.style.transform = `translateX(-${currentPosition}px)`;
            }
        });
    }
});