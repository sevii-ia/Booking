(function () {
    function getAntiForgeryToken() {
        var input = document.querySelector('input[name="__RequestVerificationToken"]');
        return input ? input.value : null;
    }

    var antiforgeryToken = getAntiForgeryToken();

    document.addEventListener('click', async function (e) {
        var btn = e.target.closest('.favorite-btn');
        if (!btn) return;

        e.preventDefault();

        var listingId = parseInt(btn.dataset.listingId);
        var isFavorite = btn.dataset.isFavorite === 'true';
        var url = isFavorite ? '/Listings/RemoveFromFavorites' : '/Listings/AddToFavorites';

        btn.disabled = true;

        try {
            const resp = await fetch(url, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'RequestVerificationToken': antiforgeryToken
                },
                body: JSON.stringify({ listingId: listingId }),
                credentials: 'same-origin'
            });

            if (resp.status === 401) {
                const returnUrl = encodeURIComponent(window.location.pathname + window.location.search);
                window.location.href = '/Auth/Login?returnUrl=' + returnUrl;
                return;
            }


            if (!resp.ok) throw new Error('Network response was not ok');

            const result = await resp.json();

            btn.dataset.isFavorite = (!isFavorite).toString();

            if (result.action === "added") {
                btn.innerHTML = '<i class="fa-solid fa-heart" style="color:#FF0000"></i>';
            } else {
                btn.innerHTML = '<i class="fa-regular fa-heart text-black"></i>';
            }
        } catch (err) {
            console.error(err);
            alert('Помилка при зміні улюбленого. Спробуйте ще раз.');
        } finally {
            btn.disabled = false;
        }
    });
})();
