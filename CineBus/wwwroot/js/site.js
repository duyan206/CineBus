// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

const translations = {
    'VN': {
        'nav_home': 'Trang chủ',
        'nav_schedule': 'Lịch trình',
        'nav_search': 'Tra cứu vé',
        'nav_offers': 'Ưu đãi',
        'hero_title': 'Hành trình Đẳng cấp & Thư giãn',
        'hero_subtitle': 'Trải nghiệm không gian rạp phim trên từng dặm đường cùng Cine Bus',
        'departure': 'Điểm đi',
        'arrival': 'Điểm đến',
        'dep_date': 'Ngày khởi hành',
        'select_departure': 'Chọn điểm đi...',
        'select_arrival': 'Chọn điểm đến...',
        'lunar_support': 'Hỗ trợ tra cứu ngày Âm lịch',
        'search_btn': 'TÌM CHUYẾN XE',
        'popular_title': 'Tuyển Tập Hành Trình Yêu Thích',
        'hanoi': 'Hà Nội',
        'sapa': 'Sapa',
        'saigon': 'Sài Gòn',
        'dalat': 'Đà Lạt',
        'halong': 'Hạ Long',
        'sapa_desc': 'Trải nghiệm khoang giường nằm đôi cực chill, ngắm đèo sương mù Tây Bắc.',
        'dalat_desc': 'Chuyến xe đêm đầy thư giãn với tai nghe chống ồn, thức giấc giữa mây ngàn.',
        'halong_desc': 'Limousine siêu tốc 9 chỗ, kết nối trực tiếp cao tốc trong 2.5 giờ.',
        'from': 'Từ',
        'book_now': 'Đặt vé ngay',
        'footer_desc': 'Hệ thống xe giường nằm cao cấp & Limousine liên tỉnh mang phong cách rạp phim. Trải nghiệm hành trình thư giãn và sang trọng.',
        'footer_contact': 'Liên hệ',
        'footer_connect': 'Kết nối',
        'footer_admin': 'Quản trị viên',
        'footer_rights': '© 2026 - Cine Bus Vietnam. All rights reserved.'
    },
    'EN': {
        'nav_home': 'Home',
        'nav_schedule': 'Schedule',
        'nav_search': 'Search Tickets',
        'nav_offers': 'Offers',
        'hero_title': 'Premium & Relaxing Journey',
        'hero_subtitle': 'Experience cinematic space on every mile with Cine Bus',
        'departure': 'Departure',
        'arrival': 'Arrival',
        'dep_date': 'Departure Date',
        'select_departure': 'Select departure...',
        'select_arrival': 'Select arrival...',
        'lunar_support': 'Lunar calendar supported',
        'search_btn': 'SEARCH TRIPS',
        'popular_title': 'Popular Routes Collection',
        'hanoi': 'Hanoi',
        'sapa': 'Sapa',
        'saigon': 'Saigon',
        'dalat': 'Dalat',
        'halong': 'Halong',
        'sapa_desc': 'Experience ultra chill double sleeper cabins, misty mountain passes.',
        'dalat_desc': 'Relaxing night trip with noise-canceling headphones, waking up in clouds.',
        'halong_desc': 'High-speed 9-seat Limousine, direct highway connection in 2.5 hours.',
        'from': 'From',
        'book_now': 'Book now',
        'footer_desc': 'Premium sleeper & Limousine intercity bus system with a cinematic style. Experience a relaxing and luxurious journey.',
        'footer_contact': 'Contact Us',
        'footer_connect': 'Connect',
        'footer_admin': 'Admin Panel',
        'footer_rights': '© 2026 - Cine Bus Vietnam. All rights reserved.'
    }
};

function applyTranslation(lang) {
    document.querySelectorAll('[data-i18n]').forEach(el => {
        const key = el.getAttribute('data-i18n');
        if (translations[lang] && translations[lang][key]) {
            el.innerText = translations[lang][key];
        }
    });
}

// Restore saved language on load
document.addEventListener("DOMContentLoaded", () => {
    let savedLang = localStorage.getItem('lang') || 'VN';
    let savedFlag = localStorage.getItem('flag') || 'https://upload.wikimedia.org/wikipedia/commons/2/21/Flag_of_Vietnam.svg';
    
    const langSpan = document.getElementById('currentLang');
    const flagImg = document.getElementById('currentFlag');
    
    if (langSpan && flagImg) {
        langSpan.innerText = savedLang;
        flagImg.src = savedFlag;
    }
    
    applyTranslation(savedLang);
});
