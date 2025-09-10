// Global variables - Updated for cache busting
let currentUser = null;
let allStudents = [];
let allTeachers = [];
let allCourses = [];
const API_BASE_URL = 'http://localhost:5210/api'; // Backend API URL

// DOM Content Loaded
document.addEventListener('DOMContentLoaded', function() {
    initializeApp();
});

// Initialize Application
function initializeApp() {
    // Check if user is logged in
    const savedUser = localStorage.getItem('currentUser');
    if (savedUser) {
        currentUser = JSON.parse(savedUser);
        showDashboard();
    } else {
        showSection('login');
    }

    // Setup event listeners
    setupEventListeners();
}

// Setup Event Listeners
function setupEventListeners() {
    // Login form
    document.getElementById('loginForm').addEventListener('submit', handleLogin);
    
    // Register form
    document.getElementById('registerForm').addEventListener('submit', handleRegister);
    
    // Student form
    document.getElementById('studentForm').addEventListener('submit', handleStudentCreate);
    
    // Teacher form
    document.getElementById('teacherForm').addEventListener('submit', handleTeacherCreate);
    
    // Course form
    document.getElementById('courseForm').addEventListener('submit', handleCourseCreate);
    
    // Close modals when clicking outside
    window.addEventListener('click', function(event) {
        if (event.target.classList.contains('modal')) {
            event.target.style.display = 'none';
        }
    });
}

// Navigation Functions
function showSection(sectionName) {
    // Hide all sections
    document.querySelectorAll('.section').forEach(section => {
        section.classList.remove('active');
    });
    
    // Show selected section
    document.getElementById(sectionName).classList.add('active');
    
    // Update navigation
    updateNavigation(sectionName);
    
    // Load data if dashboard
    if (sectionName === 'dashboard' && currentUser) {
        loadDashboardData();
    }
}

function updateNavigation(sectionName) {
    const navLinks = document.querySelectorAll('.nav-link');
    navLinks.forEach(link => {
        link.style.display = 'none';
    });
    
    if (sectionName === 'dashboard') {
        document.getElementById('dashboardLink').style.display = 'block';
        document.getElementById('logoutLink').style.display = 'block';
    } else {
        document.querySelectorAll('.nav-link').forEach(link => {
            if (link.textContent === 'Giriş' || link.textContent === 'Kayıt Ol') {
                link.style.display = 'block';
            }
        });
    }
}

function toggleMenu() {
    const navMenu = document.getElementById('navMenu');
    navMenu.classList.toggle('active');
}

// Authentication Functions
async function handleLogin(event) {
    event.preventDefault();
    
    const formData = new FormData(event.target);
    const loginData = {
        email: formData.get('email'),
        password: formData.get('password')
    };
    
    showLoading();
    
    try {
        const response = await fetch(`${API_BASE_URL}/auth/login`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify(loginData)
        });
        
        const result = await response.json();
        
        if (response.ok) {
            currentUser = result.user;
            localStorage.setItem('currentUser', JSON.stringify(currentUser));
            showToast('Giriş başarılı!', 'success');
            showDashboard();
        } else {
            showToast(result.message || 'Giriş başarısız!', 'error');
        }
    } catch (error) {
        showToast('Bağlantı hatası!', 'error');
        console.error('Login error:', error);
    } finally {
        hideLoading();
    }
}

async function handleRegister(event) {
    event.preventDefault();
    
    const formData = new FormData(event.target);
    const registerData = {
        firstName: formData.get('firstName'),
        lastName: formData.get('lastName'),
        email: formData.get('email'),
        password: formData.get('password'),
        role: formData.get('role')
    };
    
    showLoading();
    
    try {
        const response = await fetch(`${API_BASE_URL}/auth/register`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify(registerData)
        });
        
        const result = await response.json();
        
        if (response.ok) {
            showToast('Kayıt başarılı! Giriş yapabilirsiniz.', 'success');
            showSection('login');
            // Formu temizle
            event.target.reset();
        } else {
            showToast(result.message || 'Kayıt başarısız!', 'error');
        }
    } catch (error) {
        showToast('Bağlantı hatası!', 'error');
        console.error('Register error:', error);
    } finally {
        hideLoading();
    }
}

function logout() {
    currentUser = null;
    allStudents = [];
    allTeachers = [];
    allCourses = [];
    localStorage.removeItem('currentUser');
    showSection('login');
    showToast('Çıkış yapıldı.', 'success');
}

// Dashboard Functions
async function loadDashboardData() {
    if (!currentUser) return;
    
    showLoading();
    
    try {
        // Update user info
        document.getElementById('userName').textContent = `${currentUser.firstName} ${currentUser.lastName}`;
        document.getElementById('userEmail').textContent = currentUser.email;
        
        // Show role-based content
        showRoleBasedContent();
        
        // Load initial data based on role
        if (currentUser.role === 'Admin') {
            await loadAllStudents();
            await loadAllTeachers();
            await loadAllCourses();
        } else if (currentUser.role === 'Teacher') {
            await loadMyCourses();
        } else if (currentUser.role === 'Student') {
            await loadStudentInfo();
        }
        
    } catch (error) {
        showToast('Veri yüklenirken hata oluştu!', 'error');
        console.error('Dashboard load error:', error);
    } finally {
        hideLoading();
    }
}

function showRoleBasedContent() {
    // Hide all role content
    document.getElementById('adminContent').style.display = 'none';
    document.getElementById('teacherContent').style.display = 'none';
    document.getElementById('studentContent').style.display = 'none';
    
    // Show appropriate content based on role
    if (currentUser && currentUser.role === 'Admin') {
        document.getElementById('adminContent').style.display = 'block';
    } else if (currentUser && currentUser.role === 'Teacher') {
        document.getElementById('teacherContent').style.display = 'block';
    } else if (currentUser && currentUser.role === 'Student') {
        document.getElementById('studentContent').style.display = 'block';
    }
}

// Data Loading Functions
async function loadAllStudents() {
    try {
        const response = await fetch(`${API_BASE_URL}/students`);
        if (response.ok) {
            allStudents = await response.json();
            displayData(allStudents, 'students');
        }
    } catch (error) {
        console.error('Load students error:', error);
    }
}

async function loadAllTeachers() {
    try {
        const response = await fetch(`${API_BASE_URL}/teachers`);
        if (response.ok) {
            allTeachers = await response.json();
            displayData(allTeachers, 'teachers');
        }
    } catch (error) {
        console.error('Load teachers error:', error);
    }
}

async function loadAllCourses() {
    try {
        const response = await fetch(`${API_BASE_URL}/courses`);
        if (response.ok) {
            allCourses = await response.json();
        }
    } catch (error) {
        console.error('Load courses error:', error);
    }
}

async function loadAllTeachers() {
    try {
        const response = await fetch(`${API_BASE_URL}/teachers`);
        if (response.ok) {
            const teachers = await response.json();
            displayData(teachers, 'teachers');
        }
    } catch (error) {
        console.error('Load teachers error:', error);
    }
}

async function loadMyCourses() {
    try {
        if (currentUser.role === 'Teacher') {
            const response = await fetch(`${API_BASE_URL}/teachers/${currentUser.id}/courses`);
            if (response.ok) {
                const courses = await response.json();
                displayData(courses, 'courses');
            }
        } else if (currentUser.role === 'Student') {
            const response = await fetch(`${API_BASE_URL}/students/${currentUser.id}/enrollments`);
            if (response.ok) {
                const enrollments = await response.json();
                displayData(enrollments, 'enrollments');
            }
        }
    } catch (error) {
        console.error('Load my courses error:', error);
    }
}

async function loadMyInfo() {
    try {
        if (currentUser.role === 'Student') {
            const response = await fetch(`${API_BASE_URL}/students/${currentUser.id}`);
            if (response.ok) {
                const student = await response.json();
                displayData([student], 'student');
            }
        }
    } catch (error) {
        console.error('Load my info error:', error);
    }
}

async function loadMyGrades() {
    try {
        if (currentUser.role === 'Student') {
            const response = await fetch(`${API_BASE_URL}/students/${currentUser.id}/enrollments`);
            if (response.ok) {
                const enrollments = await response.json();
                displayData(enrollments, 'grades');
            }
        }
    } catch (error) {
        console.error('Load my grades error:', error);
    }
}

function displayData(data, type) {
    // Determine which panel is active
    let dataContent, dataTitle, dataDisplay;
    
    if (document.getElementById('adminContent').style.display !== 'none') {
        // Admin panel is active
        dataContent = document.getElementById('adminDataContent');
        dataTitle = document.getElementById('adminDataTitle');
        dataDisplay = document.getElementById('adminDataDisplay');
    } else if (document.getElementById('teacherContent').style.display !== 'none') {
        // Teacher panel is active
        dataContent = document.getElementById('teacherDataContent');
        dataTitle = document.getElementById('teacherDataTitle');
        dataDisplay = document.getElementById('teacherDataDisplay');
    } else if (document.getElementById('studentContent').style.display !== 'none') {
        // Student panel is active
        dataContent = document.getElementById('studentDataContent');
        dataTitle = document.getElementById('studentDataTitle');
        dataDisplay = document.getElementById('studentDataDisplay');
    } else {
        // Fallback to old IDs for backward compatibility
        dataContent = document.getElementById('dataContent');
        dataTitle = document.getElementById('dataTitle');
        dataDisplay = document.getElementById('dataDisplay');
    }
    
    dataContent.innerHTML = '';
    dataDisplay.style.display = 'block';
    
    if (!data || data.length === 0) {
        let message = 'Veri bulunamadı.';
        
        // Öğrenci paneli için spesifik mesajlar
        if (document.getElementById('studentContent').style.display !== 'none') {
            switch(type) {
                case 'studentGrades':
                    message = 'Henüz hiç notunuz bulunmuyor.';
                    break;
                case 'studentComments':
                    message = 'Henüz öğretmen yorumunuz bulunmuyor.';
                    break;
                case 'studentAttendance':
                    message = 'Henüz devamsızlık kaydınız bulunmuyor.';
                    break;
                case 'studentCourses':
                    message = 'Henüz hiç dersiniz bulunmuyor.';
                    break;
                default:
                    message = 'Veri bulunamadı.';
            }
        }
        
        dataContent.innerHTML = `<div class="no-data-message"><p>${message}</p></div>`;
        return;
    }
    
    if (type === 'students') {
        dataTitle.textContent = `Öğrenciler (${data.length})`;
    } else if (type === 'teachers') {
        dataTitle.textContent = `Öğretmenler (${data.length})`;
    } else if (type === 'courses') {
        dataTitle.textContent = `Dersler (${data.length})`;
    } else if (type === 'enrollments') {
        dataTitle.textContent = `Kayıtlarım (${data.length})`;
    } else if (type === 'student') {
        dataTitle.textContent = `Öğrenci Bilgileri`;
    } else if (type === 'courseStudents') {
        dataTitle.innerHTML = `
            <div style="display: flex; align-items: center; gap: 15px;">
                <button class="btn btn-sm btn-secondary" onclick="goBackToCourses()" style="margin: 0;">
                    <i class="fas fa-arrow-left"></i> Geri
                </button>
                <span>Ders Öğrencileri (${data.length})</span>
            </div>
        `;
    } else if (type === 'studentProfile') {
        dataTitle.textContent = `Bilgilerim`;
    } else if (type === 'studentCourses') {
        dataTitle.textContent = `Derslerim (${data.length})`;
    } else if (type === 'studentGrades') {
        dataTitle.textContent = `Notlarım (${data.length})`;
    } else if (type === 'studentComments') {
        dataTitle.textContent = `Öğretmen Yorumları (${data.length})`;
    } else if (type === 'studentAttendance') {
        dataTitle.textContent = `Devamsızlık Durumum (${data.length})`;
    }
    
    data.forEach(item => {
        const dataItem = document.createElement('div');
        dataItem.className = 'data-item';
        
        if (type === 'students') {
            dataItem.innerHTML = `
                <div style="display: flex; justify-content: space-between; align-items: center;">
                    <div>
                        <h5>${item.firstName} ${item.lastName}</h5>
                        <p><span class="badge">Öğrenci No:</span> ${item.studentNumber}</p>
                        <p><span class="badge">Bölüm:</span> ${item.department}</p>
                        <p><span class="badge">Sınıf:</span> ${item.class}</p>
                        <p><span class="badge">E-posta:</span> ${item.email}</p>
                    </div>
                    <div>
                        <button class="btn btn-sm btn-primary" onclick="editStudent(${item.id})">
                            <i class="fas fa-edit"></i> Düzenle
                        </button>
                        <!-- <button class="btn btn-sm btn-danger" onclick="deleteStudent(${item.id})">
                            <i class="fas fa-trash"></i> Sil
                        </button> -->
                    </div>
                </div>
            `;
        } else if (type === 'teachers') {
            dataItem.innerHTML = `
                <div style="display: flex; justify-content: space-between; align-items: center;">
                    <div>
                        <h5>${item.firstName} ${item.lastName}</h5>
                        <p><span class="badge">Personel No:</span> ${item.employeeNumber}</p>
                        <p><span class="badge">Ünvan:</span> ${item.title}</p>
                        <p><span class="badge">Bölüm:</span> ${item.department}</p>
                        <p><span class="badge">E-posta:</span> ${item.email}</p>
                    </div>
                    <div>
                        <button class="btn btn-sm btn-primary" onclick="editTeacher(${item.id})">
                            <i class="fas fa-edit"></i> Düzenle
                        </button>
                        <!-- <button class="btn btn-sm btn-danger" onclick="deleteTeacher(${item.id})">
                            <i class="fas fa-trash"></i> Sil
                        </button> -->
                    </div>
                </div>
            `;
        } else if (type === 'courses') {
            const statusText = getStatusText(item.status);
            const statusClass = getStatusClass(item.status);
            
            dataItem.innerHTML = `
                <div style="display: flex; justify-content: space-between; align-items: center;">
                    <div>
                        <h5>${item.courseName}</h5>
                        <p><span class="badge">Ders Kodu:</span> ${item.courseCode}</p>
                        <p><span class="badge">Öğretmen:</span> ${item.teacherName}</p>
                        <p><span class="badge">Kredi:</span> ${item.credit}</p>
                        <p><span class="badge ${statusClass}">Durum:</span> ${statusText}</p>
                        <p><span class="badge">Öğrenci Sayısı:</span> ${item.enrollmentCount || 0}</p>
                    </div>
                    <div>
                        <button class="btn btn-sm btn-info" onclick="viewCourseStudents(${item.id})">
                            <i class="fas fa-users"></i> Öğrenciler
                        </button>
                        <button class="btn btn-sm btn-success" onclick="showEnrollStudentModal(${item.id})">
                            <i class="fas fa-user-plus"></i> Öğrenci Ekle
                        </button>
                        <button class="btn btn-sm btn-warning" onclick="updateCourseStatus(${item.id})">
                            <i class="fas fa-edit"></i> Durum Güncelle
                        </button>
                    </div>
                </div>
            `;
        } else if (type === 'enrollments') {
            dataItem.innerHTML = `
                <h5>${item.courseName}</h5>
                <p><span class="badge">Ders Kodu:</span> ${item.courseCode}</p>
                <p><span class="badge">Öğretmen:</span> ${item.teacherName}</p>
                <p><span class="badge">Durum:</span> ${item.status}</p>
                <p><span class="badge">Not:</span> ${item.grade || 'Henüz verilmedi'}</p>
            `;
        } else if (type === 'student') {
            dataItem.innerHTML = `
                <h5>${item.firstName} ${item.lastName}</h5>
                <p><span class="badge">Öğrenci No:</span> ${item.studentNumber}</p>
                <p><span class="badge">Bölüm:</span> ${item.department}</p>
                <p><span class="badge">Sınıf:</span> ${item.class}</p>
                <p><span class="badge">E-posta:</span> ${item.email}</p>
                <p><span class="badge">Telefon:</span> ${item.phoneNumber}</p>
                <p><span class="badge">Adres:</span> ${item.address}</p>
            `;
        } else if (type === 'courseStudents') {
            dataItem.innerHTML = `
                <div style="display: flex; justify-content: space-between; align-items: center;">
                    <div>
                        <h5>${item.firstName} ${item.lastName}</h5>
                        <p><span class="badge">Öğrenci No:</span> ${item.studentNumber}</p>
                        <p><span class="badge">Bölüm:</span> ${item.department}</p>
                        <p><span class="badge">Sınıf:</span> ${item.class}</p>
                        <p><span class="badge">E-posta:</span> ${item.email}</p>
                        <p><span class="badge">Kayıt Tarihi:</span> ${new Date(item.enrollmentDate).toLocaleDateString('tr-TR')}</p>
                        <p><span class="badge">Durum:</span> ${item.status}</p>
                        <p><span class="badge">Not:</span> ${item.grade || 'Henüz verilmedi'}</p>
                    </div>
                    <div>
                        <button class="btn btn-sm btn-success" onclick="showStudentGradeModal(${item.courseId}, ${item.enrollmentId}, '${item.firstName} ${item.lastName}')">
                            <i class="fas fa-star"></i> Not Ver
                        </button>
                        <button class="btn btn-sm btn-danger" onclick="removeStudentFromCourse(${item.courseId}, ${item.enrollmentId})">
                            <i class="fas fa-user-minus"></i> Çıkar
                        </button>
                    </div>
                </div>
            `;
        } else if (type === 'studentProfile') {
            dataItem.innerHTML = `
                <div class="profile-card">
                    <h4>Kişisel Bilgiler</h4>
                    <div class="profile-grid">
                        <div class="profile-item">
                            <label>Ad Soyad:</label>
                            <span>${item.firstName} ${item.lastName}</span>
                        </div>
                        <div class="profile-item">
                            <label>Öğrenci No:</label>
                            <span>${item.studentNumber}</span>
                        </div>
                        <div class="profile-item">
                            <label>E-posta:</label>
                            <span>${item.email}</span>
                        </div>
                        <div class="profile-item">
                            <label>Telefon:</label>
                            <span>${item.phoneNumber || 'Belirtilmemiş'}</span>
                        </div>
                        <div class="profile-item">
                            <label>TC Kimlik No:</label>
                            <span>${item.identityNumber}</span>
                        </div>
                        <div class="profile-item">
                            <label>Doğum Tarihi:</label>
                            <span>${new Date(item.birthDate).toLocaleDateString('tr-TR')}</span>
                        </div>
                        <div class="profile-item">
                            <label>Adres:</label>
                            <span>${item.address || 'Belirtilmemiş'}</span>
                        </div>
                        <div class="profile-item">
                            <label>Bölüm:</label>
                            <span>${item.department}</span>
                        </div>
                        <div class="profile-item">
                            <label>Sınıf:</label>
                            <span>${item.class}</span>
                        </div>
                        <div class="profile-item">
                            <label>Kayıt Tarihi:</label>
                            <span>${new Date(item.enrollmentDate).toLocaleDateString('tr-TR')}</span>
                        </div>
                    </div>
                </div>
            `;
        } else if (type === 'studentCourses') {
            dataItem.innerHTML = `
                <div class="course-card">
                    <h5>${item.courseName}</h5>
                    <p><span class="badge">Ders Kodu:</span> ${item.courseCode}</p>
                    <p><span class="badge">Öğretmen:</span> ${item.teacherName}</p>
                    <p><span class="badge">Kredi:</span> ${item.credit}</p>
                    <p><span class="badge">Bölüm:</span> ${item.department}</p>
                    <p><span class="badge">Durum:</span> <span class="badge badge-${getStatusClass(item.status)}">${getStatusText(item.status)}</span></p>
                    <p><span class="badge">Kayıt Tarihi:</span> ${new Date(item.enrollmentDate).toLocaleDateString('tr-TR')}</p>
                </div>
            `;
        } else if (type === 'studentGrades') {
            const gradeDisplay = item.hasGrade ? 
                `<span class="grade-badge grade-${item.grade >= 90 ? 'excellent' : item.grade >= 80 ? 'good' : item.grade >= 70 ? 'average' : item.grade >= 60 ? 'pass' : 'fail'}">${item.grade}</span>` :
                '<span class="grade-badge grade-pending">Henüz verilmedi</span>';
            
            dataItem.innerHTML = `
                <div class="grade-card">
                    <div class="grade-header">
                        <h5>${item.courseName}</h5>
                        ${gradeDisplay}
                    </div>
                    <p><span class="badge">Ders Kodu:</span> ${item.courseCode}</p>
                    <p><span class="badge">Öğretmen:</span> ${item.teacherName}</p>
                    <p><span class="badge">Kredi:</span> ${item.credit}</p>
                    <p><span class="badge">Durum:</span> <span class="badge badge-${getStatusClass(item.status)}">${getStatusText(item.status)}</span></p>
                    ${item.comment ? `<p><span class="badge">Öğretmen Yorumu:</span> ${item.comment}</p>` : ''}
                </div>
            `;
        } else if (type === 'studentComments') {
            dataItem.innerHTML = `
                <div class="comment-card">
                    <div class="comment-header">
                        <h5>${item.courseName}</h5>
                        <span class="comment-date">${new Date(item.enrollmentDate).toLocaleDateString('tr-TR')}</span>
                    </div>
                    <p><span class="badge">Ders Kodu:</span> ${item.courseCode}</p>
                    <p><span class="badge">Öğretmen:</span> ${item.teacherName}</p>
                    <div class="comment-content">
                        <p><span class="badge">Öğretmen Yorumu:</span></p>
                        <div class="comment-text">${item.comment}</div>
                    </div>
                </div>
            `;
        } else if (type === 'studentAttendance') {
            dataItem.innerHTML = `
                <div class="attendance-card">
                    <div class="attendance-header">
                        <h5>${item.courseName}</h5>
                        <span class="badge ${getAttendanceStatusClass(item.status)}">${getAttendanceStatusText(item.status)}</span>
                    </div>
                    <p><span class="badge">Ders Kodu:</span> ${item.courseCode}</p>
                    <p><span class="badge">Tarih:</span> ${new Date(item.date).toLocaleDateString('tr-TR')}</p>
                    <p><span class="badge">Öğrenci:</span> ${item.studentName}</p>
                    ${item.note ? `<p><span class="badge">Not:</span> ${item.note}</p>` : ''}
                </div>
            `;
        }
        
        dataContent.appendChild(dataItem);
    });
}

function hideDataDisplay(displayId = null) {
    if (displayId) {
        // Specific display ID provided
        const dataDisplay = document.getElementById(displayId);
        if (dataDisplay) {
            dataDisplay.style.display = 'none';
        }
    } else {
        // Auto-detect which display to hide
        if (document.getElementById('adminContent').style.display !== 'none') {
            const dataDisplay = document.getElementById('adminDataDisplay');
            if (dataDisplay) dataDisplay.style.display = 'none';
        } else if (document.getElementById('teacherContent').style.display !== 'none') {
            const dataDisplay = document.getElementById('teacherDataDisplay');
            if (dataDisplay) dataDisplay.style.display = 'none';
        } else if (document.getElementById('studentContent').style.display !== 'none') {
            const dataDisplay = document.getElementById('studentDataDisplay');
            if (dataDisplay) dataDisplay.style.display = 'none';
        } else {
            // Fallback
            const dataDisplay = document.getElementById('dataDisplay');
            if (dataDisplay) dataDisplay.style.display = 'none';
        }
    }
}

// Helper functions for course status
function getStatusText(status) {
    switch(status) {
        case 0: return 'Başlamadı';
        case 1: return 'Devam Ediyor';
        case 2: return 'Tamamlandı';
        case 3: return 'İptal Edildi';
        default: return 'Bilinmiyor';
    }
}

function getStatusClass(status) {
    switch(status) {
        case 0: return 'badge-secondary';
        case 1: return 'badge-success';
        case 2: return 'badge-primary';
        case 3: return 'badge-danger';
        default: return 'badge-secondary';
    }
}

// Course Management Functions
// Store current course ID for back navigation
let currentCourseId = null;

function goBackToCourses() {
    if (currentUser.role === 'Teacher') {
        loadMyCourses();
    } else if (currentUser.role === 'Admin') {
        loadAllCourses();
    }
}

async function viewCourseStudents(courseId) {
    try {
        currentCourseId = courseId; // Store course ID for back navigation
        const response = await fetch(`${API_BASE_URL}/courses/${courseId}/students`);
        if (response.ok) {
            const students = await response.json();
            displayData(students, 'courseStudents');
        } else {
            showToast('Öğrenci listesi yüklenemedi', 'error');
        }
    } catch (error) {
        console.error('View course students error:', error);
        showToast('Öğrenci listesi yüklenemedi', 'error');
    }
}

async function showEnrollStudentModal(courseId) {
    // Load all students for enrollment
    try {
        const response = await fetch(`${API_BASE_URL}/students`);
        if (response.ok) {
            const students = await response.json();
            showEnrollStudentModalWithData(courseId, students);
        }
    } catch (error) {
        console.error('Load students for enrollment error:', error);
        showToast('Öğrenci listesi yüklenemedi', 'error');
    }
}

function showEnrollStudentModalWithData(courseId, students) {
    const modal = document.getElementById('enrollStudentModal');
    const studentSelect = document.getElementById('enrollStudentSelect');
    
    // Clear previous options
    studentSelect.innerHTML = '<option value="">Öğrenci Seçin</option>';
    
    // Add students to select
    students.forEach(student => {
        const option = document.createElement('option');
        option.value = student.id;
        option.textContent = `${student.firstName} ${student.lastName} - ${student.studentNumber}`;
        studentSelect.appendChild(option);
    });
    
    // Set course ID for form submission
    document.getElementById('enrollCourseId').value = courseId;
    
    modal.style.display = 'block';
}

async function handleStudentEnrollment(event) {
    event.preventDefault();
    
    const formData = new FormData(event.target);
    const courseId = formData.get('courseId');
    const studentId = formData.get('studentId');
    
    if (!studentId) {
        showToast('Lütfen bir öğrenci seçin', 'error');
        return;
    }
    
    try {
        const response = await fetch(`${API_BASE_URL}/courses/${courseId}/enroll`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({ studentId: parseInt(studentId) })
        });
        
        if (response.ok) {
            showToast('Öğrenci başarıyla derse kaydedildi', 'success');
            closeModal('enrollStudentModal');
            // Refresh course list
            if (currentUser.role === 'Teacher') {
                loadMyCourses();
            }
        } else {
            const error = await response.json();
            showToast(error.message || 'Öğrenci kaydı başarısız', 'error');
        }
    } catch (error) {
        console.error('Enroll student error:', error);
        showToast('Öğrenci kaydı başarısız', 'error');
    }
}

async function updateCourseStatus(courseId) {
    const modal = document.getElementById('courseStatusModal');
    const statusSelect = document.getElementById('courseStatusSelect');
    
    // Set course ID for form submission
    document.getElementById('statusCourseId').value = courseId;
    
    modal.style.display = 'block';
}

async function handleCourseStatusUpdate(event) {
    event.preventDefault();
    
    const formData = new FormData(event.target);
    const courseId = formData.get('courseId');
    const status = formData.get('status');
    
    try {
        const response = await fetch(`${API_BASE_URL}/courses/${courseId}/status`, {
            method: 'PUT',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({ status: parseInt(status) })
        });
        
        if (response.ok) {
            const result = await response.json();
            showToast(result.message || 'Ders durumu başarıyla güncellendi', 'success');
            closeModal('courseStatusModal');
            // Refresh course list
            if (currentUser.role === 'Teacher') {
                loadMyCourses();
            }
        } else {
            const error = await response.json();
            showToast(error.message || 'Ders durumu güncellenemedi', 'error');
        }
    } catch (error) {
        console.error('Update course status error:', error);
        showToast('Ders durumu güncellenemedi', 'error');
    }
}

async function removeStudentFromCourse(courseId, enrollmentId) {
    if (!confirm('Bu öğrenciyi dersten çıkarmak istediğinizden emin misiniz?')) {
        return;
    }
    
    try {
        const response = await fetch(`${API_BASE_URL}/courses/${courseId}/enroll/${enrollmentId}`, {
            method: 'DELETE'
        });
        
        if (response.ok) {
            showToast('Öğrenci dersten çıkarıldı', 'success');
            // Refresh course students
            viewCourseStudents(courseId);
        } else {
            const error = await response.json();
            showToast(error.message || 'Öğrenci çıkarılamadı', 'error');
        }
    } catch (error) {
        console.error('Remove student from course error:', error);
        showToast('Öğrenci çıkarılamadı', 'error');
    }
}

// Edit and Delete Functions
async function editStudent(id) {
    try {
        const response = await fetch(`${API_BASE_URL}/students/${id}`);
        if (response.ok) {
            const student = await response.json();
            showEditStudentModal(student);
        }
    } catch (error) {
        console.error('Load student error:', error);
        showToast('Öğrenci bilgileri yüklenirken hata oluştu', 'error');
    }
}

async function editTeacher(id) {
    try {
        const response = await fetch(`${API_BASE_URL}/teachers/${id}`);
        if (response.ok) {
            const teacher = await response.json();
            showEditTeacherModal(teacher);
        }
    } catch (error) {
        console.error('Load teacher error:', error);
        showToast('Öğretmen bilgileri yüklenirken hata oluştu', 'error');
    }
}

/* Geçici olarak yorum satırına alındı
async function deleteStudent(id) {
    if (confirm('Bu öğrenciyi silmek istediğinizden emin misiniz?')) {
        try {
            const response = await fetch(`${API_BASE_URL}/students/${id}`, {
                method: 'DELETE'
            });
            
            if (response.ok) {
                showToast('Öğrenci başarıyla silindi', 'success');
                loadAllStudents(); // Refresh the list
            } else {
                showToast('Öğrenci silinirken hata oluştu', 'error');
            }
        } catch (error) {
            console.error('Delete student error:', error);
            showToast('Öğrenci silinirken hata oluştu', 'error');
        }
    }
}
*/

/* Geçici olarak yorum satırına alındı
async function deleteTeacher(id) {
    if (confirm('Bu öğretmeni silmek istediğinizden emin misiniz?')) {
        try {
            const response = await fetch(`${API_BASE_URL}/teachers/${id}`, {
                method: 'DELETE'
            });
            
            if (response.ok) {
                showToast('Öğretmen başarıyla silindi', 'success');
                loadAllTeachers(); // Refresh the list
            } else {
                showToast('Öğretmen silinirken hata oluştu', 'error');
            }
        } catch (error) {
            console.error('Delete teacher error:', error);
            showToast('Öğretmen silinirken hata oluştu', 'error');
        }
    }
}
*/

// Modal Functions
function showStudentModal() {
    document.getElementById('studentModal').style.display = 'block';
}

function showTeacherModal() {
    document.getElementById('teacherModal').style.display = 'block';
}

function showEditStudentModal(student) {
    const modal = document.getElementById('editStudentModal');
    if (!modal) {
        createEditStudentModal();
    }
    
    // Fill form with student data
    document.getElementById('editStudentId').value = student.id;
    document.getElementById('editStudentFirstName').value = student.firstName;
    document.getElementById('editStudentLastName').value = student.lastName;
    document.getElementById('editStudentEmail').value = student.email;
    document.getElementById('editStudentDepartment').value = student.department;
    document.getElementById('editStudentClass').value = student.class;
    
    document.getElementById('editStudentModal').style.display = 'block';
}

function showEditTeacherModal(teacher) {
    const modal = document.getElementById('editTeacherModal');
    if (!modal) {
        createEditTeacherModal();
    }
    
    // Fill form with teacher data
    document.getElementById('editTeacherId').value = teacher.id;
    document.getElementById('editTeacherFirstName').value = teacher.firstName;
    document.getElementById('editTeacherLastName').value = teacher.lastName;
    document.getElementById('editTeacherEmail').value = teacher.email;
    document.getElementById('editTeacherTitle').value = teacher.title;
    document.getElementById('editTeacherDepartment').value = teacher.department;
    
    document.getElementById('editTeacherModal').style.display = 'block';
}

function showCourseModal() {
    // Load teachers for course modal
    loadTeachersForCourse();
    document.getElementById('courseModal').style.display = 'block';
}

async function loadTeachersForCourse() {
    try {
        const response = await fetch(`${API_BASE_URL}/teachers`);
        if (response.ok) {
            const teachers = await response.json();
            const select = document.getElementById('courseTeacher');
            select.innerHTML = '<option value="">Öğretmen Seçin</option>';
            
            teachers.forEach(teacher => {
                const option = document.createElement('option');
                option.value = teacher.id;
                option.textContent = `${teacher.firstName} ${teacher.lastName} - ${teacher.title}`;
                select.appendChild(option);
            });
        }
    } catch (error) {
        console.error('Load teachers for course error:', error);
    }
}

function closeModal(modalId) {
    const modal = document.getElementById(modalId);
    if (modal) {
        modal.style.display = 'none';
        // If it's a dynamically created modal, remove it completely
        if (modalId === 'courseSelectionModal' || modalId === 'studentSelectionModal') {
            modal.remove();
        }
    }
}

// CRUD Functions
async function handleStudentCreate(event) {
    event.preventDefault();
    
    const formData = new FormData(event.target);
    const studentData = {
        firstName: formData.get('firstName'),
        lastName: formData.get('lastName'),
        email: formData.get('email'),
        phoneNumber: '05550000000', // Default
        identityNumber: Date.now().toString().slice(-11), // Unique TC
        birthDate: new Date('2000-01-01'), // Default
        address: 'Adres bilgisi', // Default
        password: formData.get('password'),
        studentNumber: `STU${Date.now().toString().slice(-6)}`, // Auto generate
        department: 'Bilgisayar Mühendisliği', // Default
        class: '1. Sınıf' // Default
    };
    
    showLoading();
    
    try {
        const response = await fetch(`${API_BASE_URL}/students`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify(studentData)
        });
        
        const result = await response.json();
        
        if (response.ok) {
            showToast('Öğrenci başarıyla eklendi!', 'success');
            closeModal('studentModal');
            event.target.reset();
            await loadAllStudents(); // Refresh data
        } else {
            showToast(result.message || 'Öğrenci ekleme başarısız!', 'error');
        }
    } catch (error) {
        showToast('Bağlantı hatası!', 'error');
        console.error('Student create error:', error);
    } finally {
        hideLoading();
    }
}

async function handleTeacherCreate(event) {
    event.preventDefault();
    
    const formData = new FormData(event.target);
    const teacherData = {
        firstName: formData.get('firstName'),
        lastName: formData.get('lastName'),
        email: formData.get('email'),
        phoneNumber: '05550000000', // Default
        identityNumber: Date.now().toString().slice(-11), // Unique TC
        birthDate: new Date('1980-01-01'), // Default
        address: 'Adres bilgisi', // Default
        password: formData.get('password'),
        employeeNumber: `EMP${Date.now().toString().slice(-6)}`, // Auto generate
        department: 'Bilgisayar Mühendisliği', // Default
        title: 'Öğretim Görevlisi' // Default
    };
    
    showLoading();
    
    try {
        const response = await fetch(`${API_BASE_URL}/teachers`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify(teacherData)
        });
        
        const result = await response.json();
        
        if (response.ok) {
            showToast('Öğretmen başarıyla eklendi!', 'success');
            closeModal('teacherModal');
            event.target.reset();
            await loadAllTeachers(); // Refresh data
        } else {
            showToast(result.message || 'Öğretmen ekleme başarısız!', 'error');
        }
    } catch (error) {
        showToast('Bağlantı hatası!', 'error');
        console.error('Teacher create error:', error);
    } finally {
        hideLoading();
    }
}

async function handleCourseCreate(event) {
    event.preventDefault();
    
    const formData = new FormData(event.target);
    const teacherId = parseInt(formData.get('teacherId'));
    
    if (!teacherId || isNaN(teacherId)) {
        showToast('Lütfen bir öğretmen seçin!', 'error');
        return;
    }
    
    const courseData = {
        courseCode: formData.get('courseCode'),
        courseName: formData.get('courseName'),
        description: formData.get('description'),
        teacherId: teacherId,
        credits: parseInt(formData.get('credit')),
        department: formData.get('department'),
        startDate: new Date(),
        endDate: new Date(Date.now() + 90 * 24 * 60 * 60 * 1000) // 90 days from now
    };
    
    showLoading();
    
    try {
        const response = await fetch(`${API_BASE_URL}/courses`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify(courseData)
        });
        
        const result = await response.json();
        
        if (response.ok) {
            showToast('Ders başarıyla eklendi!', 'success');
            closeModal('courseModal');
            event.target.reset();
            await loadAllCourses(); // Refresh data
        } else {
            showToast(result.message || 'Ders ekleme başarısız!', 'error');
        }
    } catch (error) {
        showToast('Bağlantı hatası!', 'error');
        console.error('Course create error:', error);
    } finally {
        hideLoading();
    }
}

// Update Functions
async function handleStudentUpdate(event) {
    event.preventDefault();
    
    const formData = new FormData(event.target);
    const studentId = formData.get('id');
    const studentData = {
        firstName: formData.get('firstName'),
        lastName: formData.get('lastName'),
        email: formData.get('email'),
        department: formData.get('department'),
        class: formData.get('class')
    };
    
    showLoading();
    
    try {
        const response = await fetch(`${API_BASE_URL}/students/${studentId}`, {
            method: 'PUT',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify(studentData)
        });
        
        if (response.ok) {
            showToast('Öğrenci başarıyla güncellendi', 'success');
            closeModal('editStudentModal');
            loadAllStudents(); // Refresh the list
        } else {
            const error = await response.json();
            showToast(error.message || 'Öğrenci güncellenirken hata oluştu', 'error');
        }
    } catch (error) {
        console.error('Update student error:', error);
        showToast('Öğrenci güncellenirken hata oluştu', 'error');
    } finally {
        hideLoading();
    }
}

async function handleTeacherUpdate(event) {
    event.preventDefault();
    
    const formData = new FormData(event.target);
    const teacherId = formData.get('id');
    const teacherData = {
        firstName: formData.get('firstName'),
        lastName: formData.get('lastName'),
        email: formData.get('email'),
        title: formData.get('title'),
        department: formData.get('department')
    };
    
    showLoading();
    
    try {
        const response = await fetch(`${API_BASE_URL}/teachers/${teacherId}`, {
            method: 'PUT',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify(teacherData)
        });
        
        if (response.ok) {
            showToast('Öğretmen başarıyla güncellendi', 'success');
            closeModal('editTeacherModal');
            loadAllTeachers(); // Refresh the list
        } else {
            const error = await response.json();
            showToast(error.message || 'Öğretmen güncellenirken hata oluştu', 'error');
        }
    } catch (error) {
        console.error('Update teacher error:', error);
        showToast('Öğretmen güncellenirken hata oluştu', 'error');
    } finally {
        hideLoading();
    }
}

// Placeholder functions for missing modals
function showCourseStatusModal() {
    // Get current course ID from the active view
    const courseId = getCurrentCourseId();
    if (!courseId) {
        showToast('Ders seçilmedi', 'error');
        return;
    }
    
    // Create course status modal
    const modal = document.createElement('div');
    modal.className = 'modal';
    modal.id = 'courseStatusModal';
    modal.innerHTML = `
        <div class="modal-content">
            <div class="modal-header">
                <h3>Ders Durumu Güncelle</h3>
                <span class="close" onclick="closeModal('courseStatusModal')">&times;</span>
            </div>
            <form id="courseStatusForm" class="modal-form" onsubmit="handleCourseStatusUpdate(event)">
                <input type="hidden" name="courseId" value="${courseId}">
                <div class="form-group">
                    <label for="status">Ders Durumu</label>
                    <select id="status" name="status" required>
                        <option value="0">Başlamadı</option>
                        <option value="1">Devam Ediyor</option>
                        <option value="2">Tamamlandı</option>
                        <option value="3">İptal Edildi</option>
                    </select>
                </div>
                <div class="modal-actions">
                    <button type="button" class="btn btn-secondary" onclick="closeModal('courseStatusModal')">İptal</button>
                    <button type="submit" class="btn btn-primary">Durumu Güncelle</button>
                </div>
            </form>
        </div>
    `;
    
    document.body.appendChild(modal);
    modal.style.display = 'block';
}

async function showStudentSelectionModal() {
    try {
        showLoading();
        
        // Remove any existing course selection modals
        const existingModal = document.getElementById('courseSelectionModal');
        if (existingModal) {
            existingModal.remove();
        }
        
        const response = await fetch(`${API_BASE_URL}/teachers/${currentUser.id}/courses`);
        
        if (response.ok) {
            const courses = await response.json();
            if (courses.length === 0) {
                showToast('Henüz dersiniz bulunmuyor', 'warning');
                return;
            }
            
            // Create course selection modal
            const modal = document.createElement('div');
            modal.className = 'modal';
            modal.id = 'courseSelectionModal';
            modal.innerHTML = `
                <div class="modal-content">
                    <div class="modal-header">
                        <h3>Ders Seçin</h3>
                        <span class="close" onclick="closeModal('courseSelectionModal')">&times;</span>
                    </div>
                    <div class="modal-body">
                        <p>Yorum yapmak istediğiniz öğrencinin dersini seçin:</p>
                        <div class="course-list">
                            ${courses.map(course => `
                                <div class="course-item" onclick="selectCourseForComment(${course.id}, '${course.courseName}')">
                                    <h4>${course.courseName}</h4>
                                    <p><strong>Kod:</strong> ${course.courseCode}</p>
                                    <p><strong>Öğrenci Sayısı:</strong> ${course.enrollmentCount || 0}</p>
                                </div>
                            `).join('')}
                        </div>
                    </div>
                </div>
            `;
            
            document.body.appendChild(modal);
            modal.style.display = 'block';
            
            // Add click outside to close functionality
            modal.addEventListener('click', function(e) {
                if (e.target === modal) {
                    closeModal('courseSelectionModal');
                }
            });
        } else {
            showToast('Dersler yüklenemedi', 'error');
        }
    } catch (error) {
        console.error('Load courses error:', error);
        showToast('Dersler yüklenemedi', 'error');
    } finally {
        hideLoading();
    }
}

async function selectCourseForComment(courseId, courseName) {
    try {
        showLoading();
        
        // Remove any existing student selection modals
        const existingModal = document.getElementById('studentSelectionModal');
        if (existingModal) {
            existingModal.remove();
        }
        
        const response = await fetch(`${API_BASE_URL}/courses/${courseId}/students`);
        
        if (response.ok) {
            const students = await response.json();
            if (students.length === 0) {
                showToast('Bu derste henüz öğrenci bulunmuyor', 'warning');
                closeModal('courseSelectionModal');
                return;
            }
            
            // Create student selection modal
            const modal = document.createElement('div');
            modal.className = 'modal';
            modal.id = 'studentSelectionModal';
            modal.innerHTML = `
                <div class="modal-content">
                    <div class="modal-header">
                        <h3>Öğrenci Seçin - ${courseName}</h3>
                        <span class="close" onclick="closeModal('studentSelectionModal')">&times;</span>
                    </div>
                    <div class="modal-body">
                        <p>Yorum yapmak istediğiniz öğrenciyi seçin:</p>
                        <div class="student-list">
                            ${students.map(student => `
                                <div class="student-item" onclick="selectStudentForComment(${courseId}, ${student.enrollmentId}, '${student.firstName} ${student.lastName}')">
                                    <h4>${student.firstName} ${student.lastName}</h4>
                                    <p><strong>Öğrenci No:</strong> ${student.studentNumber}</p>
                                    <p><strong>Durum:</strong> ${student.status}</p>
                                </div>
                            `).join('')}
                        </div>
                    </div>
                </div>
            `;
            
            document.body.appendChild(modal);
            modal.style.display = 'block';
            
            // Add click outside to close functionality
            modal.addEventListener('click', function(e) {
                if (e.target === modal) {
                    closeModal('studentSelectionModal');
                }
            });
            
            closeModal('courseSelectionModal');
        } else {
            showToast('Öğrenciler yüklenemedi', 'error');
        }
    } catch (error) {
        console.error('Load students error:', error);
        showToast('Öğrenciler yüklenemedi', 'error');
    } finally {
        hideLoading();
    }
}

function selectStudentForComment(courseId, enrollmentId, studentName) {
    closeModal('studentSelectionModal');
    showStudentCommentModal(courseId, enrollmentId, studentName);
}

function showStudentGradeModal(courseId, enrollmentId, studentName) {
    const modal = document.getElementById('studentGradeModal');
    const studentNameElement = document.getElementById('gradeStudentName');
    const enrollmentIdInput = document.getElementById('gradeEnrollmentId');
    const courseIdInput = document.getElementById('gradeCourseId');

    studentNameElement.textContent = studentName;
    enrollmentIdInput.value = enrollmentId;
    courseIdInput.value = courseId;

    // Clear previous values
    document.getElementById('studentGrade').value = '';
    modal.style.display = 'block';
}

function showStudentCommentModal(courseId, enrollmentId, studentName) {
    const modal = document.getElementById('studentCommentModal');
    const studentNameElement = document.getElementById('commentStudentName');
    const enrollmentIdInput = document.getElementById('commentEnrollmentId');
    const courseIdInput = document.getElementById('commentCourseId');
    
    studentNameElement.textContent = studentName;
    enrollmentIdInput.value = enrollmentId;
    courseIdInput.value = courseId;
    
    // Clear previous values
    document.getElementById('studentComment').value = '';
    
    modal.style.display = 'block';
}

async function handleStudentComment(event) {
    event.preventDefault();
    
    const formData = new FormData(event.target);
    const courseId = formData.get('courseId');
    const enrollmentId = formData.get('enrollmentId');
    const comment = formData.get('comment');
    
    if (!comment || comment.trim() === '') {
        showToast('Lütfen bir yorum girin', 'error');
        return;
    }
    
    try {
        const endpoint = `${API_BASE_URL}/courses/${courseId}/students/${enrollmentId}/comment`;
        const body = {
            comment: comment.trim()
        };
        const successMessage = 'Öğrenci yorumu başarıyla eklendi';
        
        const response = await fetch(endpoint, {
            method: 'PUT',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(body)
        });
        
        if (response.ok) {
            showToast(successMessage, 'success');
            closeModal('studentCommentModal');
            // Refresh course students if we're viewing them
            const currentDisplay = document.querySelector('.data-display[style*="block"]');
            if (currentDisplay && currentDisplay.id.includes('DataDisplay')) {
                // Find the course ID from the current view
                const courseId = getCurrentCourseId();
                if (courseId) {
                    viewCourseStudents(courseId);
                }
            }
        } else {
            const error = await response.json();
            showToast(error.message || 'Yorum güncellenemedi', 'error');
        }
    } catch (error) {
        console.error('Update student comment error:', error);
        showToast('Yorum güncellenemedi', 'error');
    }
}

function getCurrentCourseId() {
    // Try to get course ID from the current view
    // This is a simple implementation - in a real app you'd track this better
    const courseItems = document.querySelectorAll('.data-item');
    for (let item of courseItems) {
        const buttons = item.querySelectorAll('button[onclick*="viewCourseStudents"]');
        if (buttons.length > 0) {
            const onclick = buttons[0].getAttribute('onclick');
            const match = onclick.match(/viewCourseStudents\((\d+)\)/);
            if (match) {
                return match[1];
            }
        }
    }
    return null;
}

async function handleStudentGrade(event) {
    event.preventDefault();

    const formData = new FormData(event.target);
    const courseId = formData.get('courseId');
    const enrollmentId = formData.get('enrollmentId');
    const grade = formData.get('grade');

    if (!grade || grade.trim() === '') {
        showToast('Lütfen bir not girin', 'error');
        return;
    }

    const gradeValue = parseInt(grade);
    if (isNaN(gradeValue) || gradeValue < 0 || gradeValue > 100) {
        showToast('Not 0-100 arasında olmalıdır', 'error');
        return;
    }

    try {
        const endpoint = `${API_BASE_URL}/courses/${courseId}/students/${enrollmentId}/grade`;
        const body = {
            grade: gradeValue
        };
        const successMessage = 'Öğrenci notu başarıyla güncellendi';

        const response = await fetch(endpoint, {
            method: 'PUT',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(body)
        });

        if (response.ok) {
            showToast(successMessage, 'success');
            closeModal('studentGradeModal');
            const currentDisplay = document.querySelector('.data-display[style*="block"]');
            if (currentDisplay && currentDisplay.id.includes('DataDisplay')) {
                viewCourseStudents(courseId);
            }
        } else {
            const error = await response.json();
            showToast(error.message || 'Not güncellenemedi', 'error');
        }
    } catch (error) {
        console.error('Update student grade error:', error);
        showToast('Not güncellenemedi', 'error');
    }
}

// Utility Functions
function showLoading() {
    document.getElementById('loadingOverlay').style.display = 'block';
}

function hideLoading() {
    document.getElementById('loadingOverlay').style.display = 'none';
}

function showToast(message, type = 'info') {
    const toastContainer = document.getElementById('toastContainer');
    const toast = document.createElement('div');
    toast.className = `toast ${type}`;
    toast.textContent = message;
    
    toastContainer.appendChild(toast);
    
    // Auto remove after 5 seconds
    setTimeout(() => {
        toast.remove();
    }, 5000);
}

function formatDate(dateString) {
    const date = new Date(dateString);
    return date.toLocaleDateString('tr-TR', {
        year: 'numeric',
        month: 'short',
        day: 'numeric',
        hour: '2-digit',
        minute: '2-digit'
    });
}

function showDashboard() {
    showSection('dashboard');
}

// Student Functions
async function loadStudentInfo() {
    try {
        showLoading();
        const response = await fetch(`${API_BASE_URL}/students/${currentUser.id}/profile`);
        
        if (response.ok) {
            const studentInfo = await response.json();
            displayData([studentInfo], 'studentProfile');
        } else {
            showToast('Bilgiler yüklenemedi', 'error');
        }
    } catch (error) {
        console.error('Load student info error:', error);
        showToast('Bilgiler yüklenemedi', 'error');
    } finally {
        hideLoading();
    }
}

async function loadStudentCourses() {
    try {
        showLoading();
        const response = await fetch(`${API_BASE_URL}/students/${currentUser.id}/grades`);
        
        if (response.ok) {
            const enrollments = await response.json();
            displayData(enrollments, 'studentCourses');
        } else {
            showToast('Dersler yüklenemedi', 'error');
        }
    } catch (error) {
        console.error('Load student courses error:', error);
        showToast('Dersler yüklenemedi', 'error');
    } finally {
        hideLoading();
    }
}

async function loadStudentGrades() {
    try {
        showLoading();
        const response = await fetch(`${API_BASE_URL}/students/${currentUser.id}/grades`);
        
        if (response.ok) {
            const grades = await response.json();
            displayData(grades, 'studentGrades');
        } else {
            showToast('Notlar yüklenemedi', 'error');
        }
    } catch (error) {
        console.error('Load student grades error:', error);
        showToast('Notlar yüklenemedi', 'error');
    } finally {
        hideLoading();
    }
}

async function loadStudentComments() {
    try {
        showLoading();
        const response = await fetch(`${API_BASE_URL}/students/${currentUser.id}/grades`);
        
        if (response.ok) {
            const enrollments = await response.json();
            // Filter only enrollments that have comments
            const comments = enrollments.filter(enrollment => enrollment.comment && enrollment.comment.trim() !== '');
            displayData(comments, 'studentComments');
        } else {
            showToast('Yorumlar yüklenemedi', 'error');
        }
    } catch (error) {
        console.error('Load student comments error:', error);
        showToast('Yorumlar yüklenemedi', 'error');
    } finally {
        hideLoading();
    }
}

// Attendance Functions
async function showAttendanceModal() {
    try {
        showLoading();
        const response = await fetch(`${API_BASE_URL}/teachers/${currentUser.id}/courses`);
        
        if (response.ok) {
            const courses = await response.json();
            const courseSelect = document.getElementById('attendanceCourse');
            
            // Clear and populate course select
            courseSelect.innerHTML = '<option value="">Ders Seçin</option>';
            courses.forEach(course => {
                const option = document.createElement('option');
                option.value = course.id;
                option.textContent = `${course.courseName} (${course.courseCode})`;
                courseSelect.appendChild(option);
            });
            
            // Set today's date as default
            document.getElementById('attendanceDate').value = new Date().toISOString().split('T')[0];
            
            document.getElementById('attendanceModal').style.display = 'block';
        } else {
            showToast('Dersler yüklenemedi', 'error');
        }
    } catch (error) {
        console.error('Load courses for attendance error:', error);
        showToast('Dersler yüklenemedi', 'error');
    } finally {
        hideLoading();
    }
}

async function loadCourseStudentsForAttendance() {
    const courseId = document.getElementById('attendanceCourse').value;
    const studentSelect = document.getElementById('attendanceStudent');
    
    if (!courseId) {
        studentSelect.innerHTML = '<option value="">Önce ders seçin</option>';
        return;
    }
    
    try {
        const response = await fetch(`${API_BASE_URL}/courses/${courseId}/students`);
        
        if (response.ok) {
            const students = await response.json();
            
            // Clear and populate student select
            studentSelect.innerHTML = '<option value="">Öğrenci Seçin</option>';
            students.forEach(student => {
                const option = document.createElement('option');
                option.value = student.id; // Use 'id' instead of 'studentId'
                option.textContent = `${student.firstName} ${student.lastName} (${student.studentNumber})`;
                studentSelect.appendChild(option);
            });
        } else {
            showToast('Öğrenciler yüklenemedi', 'error');
        }
    } catch (error) {
        console.error('Load students for attendance error:', error);
        showToast('Öğrenciler yüklenemedi', 'error');
    }
}

async function handleAttendanceCreate(event) {
    event.preventDefault();
    
    const formData = new FormData(event.target);
    const attendanceData = {
        studentId: parseInt(formData.get('studentId')),
        courseId: parseInt(formData.get('courseId')),
        date: new Date(formData.get('date')).toISOString(),
        status: parseInt(formData.get('status')),
        note: formData.get('note') || null
    };
    
    if (!attendanceData.studentId || !attendanceData.courseId) {
        showToast('Lütfen ders ve öğrenci seçin', 'error');
        return;
    }
    
    try {
        const response = await fetch(`${API_BASE_URL}/attendance`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(attendanceData)
        });
        
        if (response.ok) {
            showToast('Devamsızlık kaydı başarıyla oluşturuldu', 'success');
            closeModal('attendanceModal');
            event.target.reset();
        } else {
            const error = await response.json();
            showToast(error.message || 'Devamsızlık kaydı oluşturulamadı', 'error');
        }
    } catch (error) {
        console.error('Create attendance error:', error);
        showToast('Devamsızlık kaydı oluşturulamadı', 'error');
    }
}

async function loadStudentAttendance() {
    try {
        showLoading();
        const response = await fetch(`${API_BASE_URL}/attendance/student/${currentUser.id}`);
        
        if (response.ok) {
            const attendances = await response.json();
            displayData(attendances, 'studentAttendance');
        } else {
            showToast('Devamsızlık bilgileri yüklenemedi', 'error');
        }
    } catch (error) {
        console.error('Load student attendance error:', error);
        showToast('Devamsızlık bilgileri yüklenemedi', 'error');
    } finally {
        hideLoading();
    }
}

// Helper function for attendance status
function getAttendanceStatusText(status) {
    switch(status) {
        case 0: return 'Mevcut';
        case 1: return 'Devamsız';
        case 2: return 'Mazeretli';
        case 3: return 'Geç Geldi';
        default: return 'Bilinmiyor';
    }
}

function getAttendanceStatusClass(status) {
    switch(status) {
        case 0: return 'badge-success';
        case 1: return 'badge-danger';
        case 2: return 'badge-warning';
        case 3: return 'badge-info';
        default: return 'badge-secondary';
    }
}
