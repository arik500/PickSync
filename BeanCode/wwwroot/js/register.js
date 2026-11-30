const form = document.getElementById('send-form');

form.addEventListener('submit', async (event) => {
    event.preventDefault();

    const login = document.getElementById('login'); 
    const password = document.getElementById('password');
    const firstName = document.getElementById('firstName');
    const lastName = document.getElementById('lastName');
    const rememberMe = document.getElementById('remember-me');
    const role = document.getElementById('role');

    const payload = {
        login: login.value,
        password: password.value,
        firstName: firstName.value,
        lastName: lastName.value,
        rememberMe: rememberMe.checked,
        role: parseInt(role.value)
    };

    try {
        const response = await fetch('/api/account/create-account', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(payload)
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