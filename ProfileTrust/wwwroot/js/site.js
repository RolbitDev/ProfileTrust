function getRequestVerificationToken() {
    return document.querySelector('input[name="__RequestVerificationToken"]').value;
}

document.querySelectorAll('.toggle-visibility').forEach(el => {
    el.addEventListener('click', function () {
        const id = this.dataset.id;
        fetch(`/Study/ToggleVisibility/${id}`, {
            method: 'POST',
            headers: {
                'RequestVerificationToken': getRequestVerificationToken(),
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({ id })
        })
            .then(res => res.json())
            .then(data => {
                if (data.success) {
                    this.textContent = data.newStatus ? "Public" : "Private";
                    this.classList.toggle('bg-success', data.newStatus === true);
                    this.classList.toggle('bg-secondary', data.newStatus === false);
                } else {
                    alert('Error toggling visibility: ' + data.error);
                }
            })
            .catch(error => {
                alert('Network or server error toggling visibility.');
                console.error(error);
            });
    });
});
