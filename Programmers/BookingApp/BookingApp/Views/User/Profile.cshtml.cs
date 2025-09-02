@model BookingApp.Models.Dtos.UpdateUserProfileDto
@{
    ViewData["Title"] = "Мій профіль";
    Layout = "_Layout";
}
<link rel="stylesheet" href="~/css/UserProfile.css" />

<div class="page-wrap">
    <div class="grid">
        <div class="card">
            <div class="card-header">
                <div class="user-row">
                    <div class="avatar">
                        @(string.IsNullOrWhiteSpace(Model?.FirstName) ? "U" : Model.FirstName.Trim()[0].ToString().ToUpper())
                    </div>
                    <div>
                        <div class="user-name">
                            @((Model?.FirstName ?? "").Trim()) @((Model?.LastName ?? "").Trim())
                        </div>
                        <div class="rating">★★★★★ 5.0</div>
                    </div>
                </div>
            </div>

            <div class="card-body">
                @if (TempData["Message"] != null)
                {
                    <div class="alert alert-success">@TempData["Message"]</div>
                }
                @if (TempData["Error"] != null)
                {
                    <div class="alert alert-error">@TempData["Error"]</div>
                }
                <form method="post" action="/profile">
                    @Html.AntiForgeryToken()
                    <div class="form-grid">
                        <div class="form-group">
                            <label>Ім’я</label>
                            <input asp-for="FirstName" class="form-control" placeholder="Введіть своє ім’я" />
                        </div>
                        <div class="form-group">
                            <label>Прізвище</label>
                            <input asp-for="LastName" class="form-control" placeholder="Введіть своє прізвище" />
                        </div>
                        <div class="form-group">
                            <label>Стать</label>
                            <select asp-for="Sex" class="form-control">
                                <option value="">Оберіть</option>
                                <option value="чоловік">Чоловік</option>
                                <option value="жінка">Жінка</option>
                            </select>
                        </div>
                        <div class="form-group">
                            <label>День народження</label>
                            <input asp-for="Birthday" type="date" class="form-control" />
                        </div>
                        <div class="form-group">
                            <label>Пошта</label>
                            <input asp-for="Email" type="email" class="form-control" />
                        </div>
                        <div class="form-group">
                            <label>Юзернейм</label>
                            <input asp-for="UserName" class="form-control" />
                        </div>
                        <div class="form-group">
                            <label>Форма власності</label>
                            <input asp-for="OwnerType" class="form-control" />
                        </div>
                        <div class="form-group">
                            <label>Номер телефону</label>
                            <input asp-for="PhoneNumber" type="tel" class="form-control" />
                        </div>
                    </div>
                    <div style="margin-top:16px;">
                        <button type="submit" class="btn btn-primary">Зберегти</button>
                    </div>
                </form>
                <hr style="margin: 32px 0;" />
                <h3 style="font-size: 18px; margin-bottom: 12px;">Зміна пароля</h3>
                <form method="post" action="/profile/change-password">
                    @Html.AntiForgeryToken()
                    <div class="form-grid">
                        <div class="form-group password-wrapper">
                            <label for="CurrentPassword">Поточний пароль</label>
                            <div class="password-field">
                                <input id="CurrentPassword" name="CurrentPassword" type="password" class="form-control" />
                                <button type="button" class="password-toggle" data-target="CurrentPassword">
                                    <img src="@Url.Content("~/images/ui/icons/eye.svg")" alt="Показати пароль" class="eye-icon" />
                                    <img src="@Url.Content("~/images/ui/icons/eye-off.svg")" alt="Приховати пароль" class="eye-off-icon" />
                                </button>
                            </div>
                        </div>
                        <div class="form-group password-wrapper">
                            <label for="NewPassword">Новий пароль</label>
                            <div class="password-field">
                                <input id="NewPassword" name="NewPassword" type="password" class="form-control" />
                                <button type="button" class="password-toggle" data-target="NewPassword">
                                    <img src="@Url.Content("~/images/ui/icons/eye.svg")" alt="Показати пароль" class="eye-icon" />
                                    <img src="@Url.Content("~/images/ui/icons/eye-off.svg")" alt="Приховати пароль" class="eye-off-icon" />
                                </button>
                            </div>
                        </div>
                        <div class="form-group password-wrapper">
                            <label for="ConfirmPassword">Підтвердження пароля</label>
                            <div class="password-field">
                                <input id="ConfirmPassword" name="ConfirmPassword" type="password" class="form-control" />
                                <button type="button" class="password-toggle" data-target="ConfirmPassword">
                                    <img src="@Url.Content("~/images/ui/icons/eye.svg")" alt="Показати пароль" class="eye-icon" />
                                    <img src="@Url.Content("~/images/ui/icons/eye-off.svg")" alt="Приховати пароль" class="eye-off-icon" />
                                </button>
                            </div>
                        </div>
                    </div>
                    <div style="margin-top: 16px;">
                        <button type="submit" class="btn btn-primary">Змінити пароль</button>
                    </div>
                </form>
            </div>
        </div>
        <div class="actions-col">
            <div class="card">
                <div class="card-body actions-buttons">
                    <a class="btn btn-full btn-primary" href="/housing/register">Зареєструвати помешкання</a>
                    <a class="btn btn-full btn-ghost" href="/guides/register">Реєстрація на гідах / таксі</a>
                    <a class="btn btn-full btn-ghost" href="/promotions">Додати можливі акції</a>
                </div>
            </div>
        </div>
    </div>
</div>

<script>
    document.querySelectorAll('.password-toggle').forEach(toggle => {
        toggle.addEventListener('click', () => {
            const targetId = toggle.dataset.target;
            const input = document.getElementById(targetId);
            const isPasswordVisible = input.type === 'text';
            input.type = isPasswordVisible ? 'password' : 'text';
            toggle.classList.toggle('password-visible', !isPasswordVisible);
        });
    });
</script>


<style>
    .password-toggle {
        background: none;
        border: none;
        cursor: pointer;
        padding: 0;
        display: flex;
        align-items: center;
    }

        .password-toggle .eye-off-icon {
            display: none;
        }

        .password-toggle.password-visible .eye-icon {
            display: none;
        }

        .password-toggle.password-visible .eye-off-icon {
            display: inline;
        }
</style>
