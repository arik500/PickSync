const form = document.getElementById('send-form');

form.addEventListener('submit', async (event) => {
    event.preventDefault();

    const login = document.getElementById('login');
    const password = document.getElementById('password');
    const rememberMe = document.getElementById('remember-me');

    const loginData = {
        login: login.value,
        password: password.value,
        rememberMe: rememberMe.checked
    };

    try {
        const response = await fetch('/api/account/login', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(loginData)
        });

        if (response.ok) {
            window.location.href = '/';
        } else {
            const errorResult = await response.json();
            console.error('Ошибка валидации:', errorResult.errorMessage || 'Неизвестная ошибка');
        }
    } catch (error) {
        console.error('Ошибка сети или парсинга:', error);
    }
});