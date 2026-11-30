const form = document.getElementById('send-form');
const errorDiv = document.getElementById('error-div');

form.addEventListener('submit', async (event) => {
    event.preventDefault();

    const contractor = document.getElementById('contractor'); 
    const name = document.getElementById('name');
    const city = document.getElementById('city');
    const address = document.getElementById('address');

    const payload = {
        contractor: contractor.value,
        name: name.value,
        city: city.value,
        address: address.value,
    };

    try {
        const response = await fetch('/api/organization/register-organization', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(payload)
        });

        if (response.ok) {
            const result = await response.text();
            errorDiv.innerText = result;
        } else {
            const errorResult = await response.json();
            console.error('Ошибка валидации:', errorResult.errorMessage || 'Неизвестная ошибка');
            errorDiv.innerText = errorResult.errorMessage;
        }
    } catch (error) {
        console.error('Ошибка сети или парсинга:', error);
    }
});