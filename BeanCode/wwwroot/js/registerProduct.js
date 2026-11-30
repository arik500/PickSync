const form = document.getElementById('send-form');
const errorDiv = document.getElementById('error-div');

form.addEventListener('submit', async (event) => {
    event.preventDefault();

    const price = document.getElementById('price'); 
    const name = document.getElementById('name');
    const Category = document.getElementById('product-type');

    const payload = {
        price: parseFloat(price.value),
        name: name.value,
        Category: parseInt(Category.value),
    };

    try {
        const response = await fetch('/api/warehouse/register-product', {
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