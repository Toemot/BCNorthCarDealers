// API helper - minimal wrapper for fetch
const API_BASE = '';

const api = {
    async get(url) {
        const res = await fetch(API_BASE + url);
        if (!res.ok) throw await res.json();
        return res.json();
    },
    async post(url, data) {
        const res = await fetch(API_BASE + url, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(data)
        });
        if (!res.ok) throw await res.json();
        return res.json();
    },
    async put(url, data) {
        const res = await fetch(API_BASE + url, {
            method: 'PUT',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(data)
        });
        if (!res.ok) throw await res.json();
        return res.json();
    },
    async delete(url) {
        const res = await fetch(API_BASE + url, { method: 'DELETE' });
        if (!res.ok) throw await res.json();
        return res.json();
    }
};

// Toast notification
function showToast(message, type = 'success') {
    const toast = document.getElementById('toast');
    const toastBody = document.getElementById('toastBody');
    toast.className = `toast bg-${type} text-white`;
    toastBody.textContent = message;
    new bootstrap.Toast(toast).show();
}

// Confirm dialog
function confirmAction(message) {
    return confirm(message);
}

// Format currency
function formatCurrency(amount) {
    return new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' }).format(amount);
}

// Format date
function formatDate(dateString) {
    return new Date(dateString).toLocaleDateString('en-US', { year: 'numeric', month: 'short', day: 'numeric' });
}

// Populate dropdown
function populateDropdown(selectId, data, valueField, textField, placeholder = 'Select...') {
    const select = document.getElementById(selectId);
    select.innerHTML = `<option value="">${placeholder}</option>` + 
        data.map(item => `<option value="${item[valueField]}">${item[textField]}</option>`).join('');
}
