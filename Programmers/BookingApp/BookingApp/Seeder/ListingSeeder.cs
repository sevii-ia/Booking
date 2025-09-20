using BookingApp.Interfaces;
using BookingApp.Models.Entities;

namespace BookingApp.Seeder
{
    public class ListingSeeder
    {
        private readonly IListingService _listingService;
        private readonly IRepository<Listing> _listingRepository;
        private readonly IRepository<ListingAmenities> _listingAmenitiesRepository;

        public ListingSeeder(
             IListingService listingService,
             IRepository<Listing> listingRepository,
             IRepository<ListingAmenities> listingAmenitiesRepository)
        {
            _listingService = listingService;
            _listingRepository = listingRepository;
            _listingAmenitiesRepository = listingAmenitiesRepository;
        }


        public async Task SeedListingsAsync()
        {
            var listingsData = new[]
            {
                new
                {
                    Title = "Затишна квартира у центрі",
                    Description = "Сучасна квартира з усім необхідним",
                    CountryName = "Україна",
                    RegionName = "Львівська",
                    CityName = "Львів",
                    Street = "Вулиця Франка",
                    ZipCode = "79000",
                    ApartmentInfo = "3 поверх",
                    Latitude = 49.8397,
                    Longitude = 24.0297,
                    Size = 45f,
                    GuestsCount = 3,
                    PricePerDay = 1200m,
                    RealtorId = 1,
                    StayTypeId = 1,
                    PropertyTypeId = 1,
                    CategoryId = 1,
                    AllowsChildren = true,
                    ProvidesCribs = true,
                    AllowsPets = false,
                    BathroomsCount = 1,
                    CheckInFrom = new TimeSpan(14,0,0),
                    CheckInTo = new TimeSpan(22,0,0),
                    CheckOutFrom = new TimeSpan(7,0,0),
                    CheckOutTo = new TimeSpan(12,0,0),
                    AcceptLongBookings = true,
                    BookingDateOption = "AllYear",
                    PhotoUrls = new[] {
                        "images/listings/1-1.jpg",
                        "images/listings/1-2.jpg",
                        "images/listings/1-3.jpg",
                        "images/listings/1-4.jpg",
                        "images/listings/1-5.jpg",
                        "images/listings/1-6.jpg",
                        "images/listings/1-7.jpg",
                    },
                    Bedrooms = new[]
                    {
                        new { BedsCount = 1, RoomType = "Спальня" },
                        new { BedsCount = 1, RoomType = "Вітальня" }
                    },
                    AvailabilityDays = new[] { 0, 7 },
                    AmenitiesIds = new List<int> { 1, 3, 5 }
                },
                new
                {
                    Title = "Сучасна квартира біля Оперного театру",
                    Description = "Комфортна квартира з усім необхідним для відпочинку та роботи",
                    CountryName = "Україна",
                    RegionName = "Львівська",
                    CityName = "Львів",
                    Street = "Вулиця Січових Стрільців",
                    ZipCode = "79007",
                    ApartmentInfo = "5 поверх, ліфт присутній",
                    Latitude = 49.8410,
                    Longitude = 24.0315,
                    Size = 55f,
                    GuestsCount = 4,
                    PricePerDay = 4500m,
                    RealtorId = 2,
                    StayTypeId = 1,
                    PropertyTypeId = 1,
                    CategoryId = 2,
                    AllowsChildren = true,
                    ProvidesCribs = true,
                    AllowsPets = true,
                    BathroomsCount = 2,
                    CheckInFrom = new TimeSpan(15,0,0),
                    CheckInTo = new TimeSpan(21,0,0),
                    CheckOutFrom = new TimeSpan(8,0,0),
                    CheckOutTo = new TimeSpan(11,0,0),
                    AcceptLongBookings = true,
                    BookingDateOption = "AllYear",
                    PhotoUrls = new[] {
                        "images/listings/2-1.jpg",
                        "images/listings/2-2.jpg",
                        "images/listings/2-3.jpg",
                        "images/listings/2-4.jpg",
                        "images/listings/2-5.jpg",
                         "images/listings/2-6.jpg"
                    },
                    Bedrooms = new[]
                    {
                        new { BedsCount = 1, RoomType = "Спальня" },
                        new { BedsCount = 2, RoomType = "Вітальня" }
                    },
                    AvailabilityDays = new[] { 0, 14 },
                    AmenitiesIds = new List<int> { 2, 4, 6, 8 }
                },

                new
                {
                    Title = "Розкішні апартаменти біля Колізею",
                    Description = "Ці сучасні апартаменти у самому серці Риму пропонують ідеальне поєднання історії та комфорту. З вікон відкривається неперевершений вигляд на Колізей та стародавні вулиці міста. Інтер’єр виконаний у сучасному стилі з використанням натуральних матеріалів, простора вітальня з великими панорамними вікнами наповнена світлом, а спальня забезпечує максимальний затишок і тишу. Кухня обладнана сучасною технікою, щоб ви могли готувати страви вдома, а зручний балкон стане ідеальним місцем для вечірніх посиденьок з бокалом італійського вина. Апартаменти ідеально підходять для пар та невеликих сімей, які хочуть відчути справжній дух Риму, перебуваючи у безпосередній близькості до головних пам’яток.",
                    CountryName = "Італія",
                    RegionName = "Лаціо",
                    CityName = "Рим",
                    Street = "Via dei Fori Imperiali",
                    ZipCode = "00184",
                    ApartmentInfo = "3 поверх",
                    Latitude = 41.8902,
                    Longitude = 12.4922,
                    Size = 70f,
                    GuestsCount = 4,
                    PricePerDay = 6000m,
                    RealtorId = 1,
                    StayTypeId = 1, 
                    PropertyTypeId = 2,
                    CategoryId = 4,
                    AllowsChildren = true,
                    ProvidesCribs = true,
                    AllowsPets = false,
                    BathroomsCount = 1,
                    CheckInFrom = new TimeSpan(14,0,0),
                    CheckInTo = new TimeSpan(20,0,0),
                    CheckOutFrom = new TimeSpan(8,0,0),
                    CheckOutTo = new TimeSpan(11,0,0),
                    AcceptLongBookings = true,
                    BookingDateOption = "AllYear",
                    PhotoUrls = new[] {
                        "images/listings/3-1.jpg",
                        "images/listings/3-2.jpg",
                        "images/listings/3-3.jpg",
                        "images/listings/3-4.jpg",
                        "images/listings/3-5.jpg",
                        "images/listings/3-6.jpg",
                        "images/listings/3-7.jpg"
                    },
                    Bedrooms = new[]
                    {
                        new { BedsCount = 1, RoomType = "Спальня" },
                        new { BedsCount = 1, RoomType = "Вітальня" }
                    },
                    AvailabilityDays = new[] { 0, 10 },
                    AmenitiesIds = new List<int> { 1, 2, 3, 7 }
                },

                new
                {
                    Title = "Апартаменти з видом на Саграда Фамілія",
                    Description = "Розташовані у самому серці Барселони, ці апартаменти пропонують неймовірний краєвид на культовий храм Саграда Фамілія. Просторі та світлі кімнати обладнані сучасними меблями та технікою. У квартирі є дві спальні, зручна кухня, велика вітальня і стильна ванна кімната. Дизайн поєднує сучасні рішення з елементами традиційної іспанської архітектури. Це ідеальне місце для тих, хто хоче насолодитися культурою та атмосферою Барселони, маючи всі зручності сучасного помешкання. У декількох хвилинах пішки знаходяться ресторани, кав’ярні та магазини, а зручне транспортне сполучення дозволяє легко дістатися будь-якої точки міста. Ідеальний вибір для відпочинку сімей чи груп друзів.",
                    CountryName = "Іспанія",
                    RegionName = "Каталонія",
                    CityName = "Барселона",
                    Street = "Carrer de la Marina",
                    ZipCode = "08013",
                    ApartmentInfo = "7 поверх, ліфт",
                    Latitude = 41.4036,
                    Longitude = 2.1744,
                    Size = 85f,
                    GuestsCount = 5,
                    PricePerDay = 7200m,
                    RealtorId = 3,
                    StayTypeId = 1,
                    PropertyTypeId = 2,
                    CategoryId = 4,
                    AllowsChildren = true,
                    ProvidesCribs = true,
                    AllowsPets = true,
                    BathroomsCount = 2,
                    CheckInFrom = new TimeSpan(15,0,0),
                    CheckInTo = new TimeSpan(21,0,0),
                    CheckOutFrom = new TimeSpan(7,0,0),
                    CheckOutTo = new TimeSpan(12,0,0),
                    AcceptLongBookings = true,
                    BookingDateOption = "AllYear",
                    PhotoUrls = new[] {
                        "images/listings/4-1.jpg",
                        "images/listings/4-2.jpg",
                        "images/listings/4-3.jpg",
                        "images/listings/4-4.jpg",
                        "images/listings/4-5.jpg",
                        "images/listings/4-6.jpg",
                        "images/listings/4-7.jpg"
                    },
                    Bedrooms = new[]
                    {
                        new { BedsCount = 2, RoomType = "Спальня" },
                        new { BedsCount = 1, RoomType = "Вітальня" }
                    },
                    AvailabilityDays = new[] { 0, 7 },
                    AmenitiesIds = new List<int> { 2, 4, 5, 6, 8 }
                },

                new
                {
                    Title = "Затишний будинок біля Вавельського замку",
                    Description = "Цей стильний будинок у Кракові розташований лише за кілька хвилин від легендарного Вавельського замку та річки Вісла. Помешкання пропонує три просторі кімнати, сучасну кухню з повним набором техніки та велику терасу, з якої відкривається вид на старе місто. Інтер’єр виконаний у класичному європейському стилі з використанням теплих кольорів, що створюють атмосферу домашнього затишку. Будинок підходить як для короткострокового, так і для тривалого проживання. Це чудовий вибір для туристів, які хочуть зупинитися поруч із історичними пам’ятками, але водночас цінують комфорт та спокій. Неподалік є безліч кав’ярень, ресторанів і сувенірних крамниць. Це справжня знахідка для тих, хто хоче відчути атмосферу стародавнього Кракова.",
                    CountryName = "Польща",
                    RegionName = "Малопольське воєводство",
                    CityName = "Краків",
                    Street = "ul. Kanonicza",
                    ZipCode = "31-002",
                    ApartmentInfo = "2 поверх",
                    Latitude = 50.0531,
                    Longitude = 19.9366,
                    Size = 95f,
                    GuestsCount = 6,
                    PricePerDay = 5000m,
                    RealtorId = 4,
                    StayTypeId = 1,
                    PropertyTypeId = 1,
                    CategoryId = 5, 
                    AllowsChildren = true,
                    ProvidesCribs = true,
                    AllowsPets = true,
                    BathroomsCount = 2,
                    CheckInFrom = new TimeSpan(14,0,0),
                    CheckInTo = new TimeSpan(22,0,0),
                    CheckOutFrom = new TimeSpan(7,0,0),
                    CheckOutTo = new TimeSpan(11,0,0),
                    AcceptLongBookings = true,
                    BookingDateOption = "AllYear",
                    PhotoUrls = new[] {
                        "images/listings/5-1.jpg",
                        "images/listings/5-2.jpg",
                        "images/listings/5-3.jpg",
                        "images/listings/5-4.jpg",
                        "images/listings/5-5.jpg",
                        "images/listings/5-6.jpg",
                        "images/listings/5-7.jpg"
                    },
                    Bedrooms = new[]
                    {
                        new { BedsCount = 2, RoomType = "Спальня" },
                        new { BedsCount = 1, RoomType = "Вітальня" },
                        new { BedsCount = 1, RoomType = "Інші місця" }
                    },
                    AvailabilityDays = new[] { 0, 14 },
                    AmenitiesIds = new List<int> { 1, 3, 5, 7, 8 }
                },
                new
                {
                    Title = "Апартаменти біля Оперного театру",
                    Description = "Просторі апартаменти в самому центрі Львова з вікнами на Львівський оперний театр. Помешкання ідеально підходить для туристів, які хочуть відчути ритм міста та бути поруч з головними пам’ятками. Дві окремі спальні, сучасна кухня та світла вітальня роблять квартиру зручною як для короткого, так і для довготривалого перебування. В квартирі зроблено сучасний ремонт, є кондиціонер, Wi-Fi та телевізор. Поруч розташовані найкращі кав’ярні, ресторани та історичні вулиці Львова.",
                    CountryName = "Україна",
                    RegionName = "Львівська",
                    CityName = "Львів",
                    Street = "Проспект Свободи",
                    ZipCode = "79008",
                    ApartmentInfo = "4 поверх",
                    Latitude = 49.8440,
                    Longitude = 24.0266,
                    Size = 65f,
                    GuestsCount = 4,
                    PricePerDay = 3500m,
                    RealtorId = 1,
                    StayTypeId = 1,
                    PropertyTypeId = 2,
                    CategoryId = 4,
                    AllowsChildren = true,
                    ProvidesCribs = true,
                    AllowsPets = false,
                    BathroomsCount = 1,
                    CheckInFrom = new TimeSpan(14,0,0),
                    CheckInTo = new TimeSpan(21,0,0),
                    CheckOutFrom = new TimeSpan(8,0,0),
                    CheckOutTo = new TimeSpan(11,0,0),
                    AcceptLongBookings = true,
                    BookingDateOption = "AllYear",
                    PhotoUrls = new[]
                    {
                        "images/listings/6-1.jpg",
                        "images/listings/6-2.jpg",
                        "images/listings/6-3.jpg",
                        "images/listings/6-4.jpg",
                        "images/listings/6-5.jpg",
                        "images/listings/6-6.jpg",
                        "images/listings/6-7.jpg"
                    },
                    Bedrooms = new[]
                    {
                        new { BedsCount = 1, RoomType = "Спальня" },
                        new { BedsCount = 2, RoomType = "Вітальня" }
                    },
                    AvailabilityDays = new[] { 0, 7 },
                    AmenitiesIds = new List<int> { 1, 2, 4, 6 }
                },

                new
                {
                    Title = "Квартира біля Дерибасівської",
                    Description = "Затишна двокімнатна квартира в самому центрі Одеси, всього за кілька хвилин ходьби від Дерибасівської та Оперного театру. Апартаменти з сучасним ремонтом, новими меблями та усією необхідною побутовою технікою. Простора спальня, вітальня з розкладним диваном та кухня-студія створюють ідеальні умови для відпочинку. З вікон відкривається вид на історичні будівлі міста. Поруч розташовані відомі ресторани, кав’ярні та Потьомкінські сходи.",
                    CountryName = "Україна",
                    RegionName = "Одеська",
                    CityName = "Одеса",
                    Street = "Вулиця Дерибасівська",
                    ZipCode = "65000",
                    ApartmentInfo = "2 поверх",
                    Latitude = 46.4846,
                    Longitude = 30.7326,
                    Size = 60f,
                    GuestsCount = 3,
                    PricePerDay = 3200m,
                    RealtorId = 2,
                    StayTypeId = 1,
                    PropertyTypeId = 2,
                    CategoryId = 4,
                    AllowsChildren = true,
                    ProvidesCribs = false,
                    AllowsPets = true,
                    BathroomsCount = 1,
                    CheckInFrom = new TimeSpan(13,0,0),
                    CheckInTo = new TimeSpan(20,0,0),
                    CheckOutFrom = new TimeSpan(7,0,0),
                    CheckOutTo = new TimeSpan(11,0,0),
                    AcceptLongBookings = true,
                    BookingDateOption = "AllYear",
                    PhotoUrls = new[]
                    {
                        "images/listings/7-1.jpg",
                        "images/listings/7-2.jpg",
                        "images/listings/7-3.jpg",
                        "images/listings/7-4.jpg",
                        "images/listings/7-5.jpg",
                        "images/listings/7-6.jpg",
                        "images/listings/7-7.jpg"
                    },
                    Bedrooms = new[]
                    {
                        new { BedsCount = 1, RoomType = "Спальня" },
                        new { BedsCount = 1, RoomType = "Вітальня" }
                    },
                    AvailabilityDays = new[] { 0, 10 },
                    AmenitiesIds = new List<int> { 2, 3, 5, 8 }
                },

                new
                {
                    Title = "Будинок біля Софії Київської",
                    Description = "Просторий будинок в історичному центрі Києва, всього за 5 хвилин ходьби від Софійського собору. Будинок має три спальні, велику вітальню з каміном, сучасну кухню та затишний внутрішній дворик. Інтер’єр виконаний у класичному стилі з елементами сучасного дизайну. Це чудове місце для великих сімей чи компаній, які хочуть відчути атмосферу стародавнього Києва та мати зручний доступ до головних визначних пам’яток столиці.",
                    CountryName = "Україна",
                    RegionName = "Київська",
                    CityName = "Київ",
                    Street = "Володимирська вулиця",
                    ZipCode = "01001",
                    ApartmentInfo = "1 поверх, приватний будинок",
                    Latitude = 50.4520,
                    Longitude = 30.5144,
                    Size = 120f,
                    GuestsCount = 6,
                    PricePerDay = 7500m,
                    RealtorId = 3,
                    StayTypeId = 1,
                    PropertyTypeId = 1,
                    CategoryId = 5,
                    AllowsChildren = true,
                    ProvidesCribs = true,
                    AllowsPets = true,
                    BathroomsCount = 2,
                    CheckInFrom = new TimeSpan(14,0,0),
                    CheckInTo = new TimeSpan(22,0,0),
                    CheckOutFrom = new TimeSpan(8,0,0),
                    CheckOutTo = new TimeSpan(12,0,0),
                    AcceptLongBookings = true,
                    BookingDateOption = "AllYear",
                    PhotoUrls = new[]
                    {
                        "images/listings/8-1.jpg",
                        "images/listings/8-2.jpg",
                        "images/listings/8-3.jpg",
                        "images/listings/8-4.jpg",
                        "images/listings/8-5.jpg",
                        "images/listings/8-6.jpg",
                        "images/listings/8-7.jpg"
                    },
                    Bedrooms = new[]
                    {
                        new { BedsCount = 1, RoomType = "Спальня" },
                        new { BedsCount = 2, RoomType = "Вітальня" },
                        new { BedsCount = 1, RoomType = "Інші місця" }
                    },
                    AvailabilityDays = new[] { 0, 14 },
                    AmenitiesIds = new List<int> { 1, 4, 6, 7 }
                },

                new
                {
                    Title = "Затишна квартира біля парку Шевченка",
                    Description = "Затишні апартаменти у Харкові, розташовані біля Центрального парку культури та відпочинку ім. Шевченка. Світлі кімнати, сучасний інтер’єр та балкон з видом на зелену зону. Квартира обладнана кондиціонером, телевізором, Wi-Fi та повністю обладнаною кухнею. Це чудове місце для відпочинку у великому місті, але з відчуттям спокою та близькості до природи.",
                    CountryName = "Україна",
                    RegionName = "Харківська",
                    CityName = "Харків",
                    Street = "Сумська вулиця",
                    ZipCode = "61002",
                    ApartmentInfo = "6 поверх",
                    Latitude = 50.0044,
                    Longitude = 36.2314,
                    Size = 50f,
                    GuestsCount = 3,
                    PricePerDay = 2500m,
                    RealtorId = 4,
                    StayTypeId = 1,
                    PropertyTypeId = 2,
                    CategoryId = 4,
                    AllowsChildren = true,
                    ProvidesCribs = false,
                    AllowsPets = true,
                    BathroomsCount = 1,
                    CheckInFrom = new TimeSpan(14,0,0),
                    CheckInTo = new TimeSpan(21,0,0),
                    CheckOutFrom = new TimeSpan(7,0,0),
                    CheckOutTo = new TimeSpan(11,0,0),
                    AcceptLongBookings = true,
                    BookingDateOption = "AllYear",
                    PhotoUrls = new[]
                    {
                        "images/listings/9-1.jpg",
                        "images/listings/9-2.jpg",
                        "images/listings/9-3.jpg",
                        "images/listings/9-4.jpg",
                        "images/listings/9-5.jpg",
                        "images/listings/9-6.jpg",
                        "images/listings/9-7.jpg"
                    },
                    Bedrooms = new[]
                    {
                        new { BedsCount = 1, RoomType = "Спальня" },
                        new { BedsCount = 1, RoomType = "Вітальня" }
                    },
                    AvailabilityDays = new[] { 0, 7 },
                    AmenitiesIds = new List<int> { 2, 3, 6 }
                },

                new
                {
                    Title = "Будинок біля моря у Чорноморську",
                    Description = "Просторий приватний будинок біля узбережжя Чорного моря в Чорноморську. Помешкання має три спальні, вітальню-студію, кухню з виходом на терасу та власний сад. До пляжу можна дійти за 10 хвилин. Це ідеальне місце для літнього відпочинку всією сім’єю. Будинок обладнаний кондиціонером, пральною машиною, телевізором та барбекю-зоною. Поруч є магазини, кафе та автобусна зупинка.",
                    CountryName = "Україна",
                    RegionName = "Одеська",
                    CityName = "Чорноморськ",
                    Street = "Приморська вулиця",
                    ZipCode = "68001",
                    ApartmentInfo = "1 поверх, приватний будинок",
                    Latitude = 46.3019,
                    Longitude = 30.6640,
                    Size = 100f,
                    GuestsCount = 7,
                    PricePerDay = 4800m,
                    RealtorId = 2,
                    StayTypeId = 1,
                    PropertyTypeId = 1,
                    CategoryId = 5,
                    AllowsChildren = true,
                    ProvidesCribs = true,
                    AllowsPets = true,
                    BathroomsCount = 2,
                    CheckInFrom = new TimeSpan(15,0,0),
                    CheckInTo = new TimeSpan(21,0,0),
                    CheckOutFrom = new TimeSpan(8,0,0),
                    CheckOutTo = new TimeSpan(12,0,0),
                    AcceptLongBookings = true,
                    BookingDateOption = "AllYear",
                    PhotoUrls = new[]
                    {
                        "images/listings/10-1.jpg",
                        "images/listings/10-2.jpg",
                        "images/listings/10-3.jpg",
                        "images/listings/10-4.jpg",
                        "images/listings/10-5.jpg",
                        "images/listings/10-6.jpg",
                        "images/listings/10-7.jpg"
                    },
                    Bedrooms = new[]
                    {
                        new { BedsCount = 2, RoomType = "Спальня" },
                        new { BedsCount = 1, RoomType = "Вітальня" },
                        new { BedsCount = 2, RoomType = "Інші місця" }
                    },
                    AvailabilityDays = new[] { 0, 14 },
                    AmenitiesIds = new List<int> { 1, 3, 4, 7, 8 }
                },

                new
                {
                    Title = "Апартаменти біля ринку у Чернівцях",
                    Description = "Затишна квартира в самому центрі Чернівців, поруч із Центральною площею та відомим театром. Помешкання складається з однієї спальні, вітальні та невеликої кухні. Ідеально підходить для пари або сім’ї з дитиною. Інтер’єр виконаний у світлих тонах, є телевізор, Wi-Fi та кондиціонер. Вікна виходять на тиху вуличку. Поруч кафе, ресторани та історичні пам’ятки.",
                    CountryName = "Україна",
                    RegionName = "Чернівецька",
                    CityName = "Чернівці",
                    Street = "Вулиця Ольги Кобилянської",
                    ZipCode = "58000",
                    ApartmentInfo = "3 поверх",
                    Latitude = 48.2915,
                    Longitude = 25.9403,
                    Size = 45f,
                    GuestsCount = 2,
                    PricePerDay = 2000m,
                    RealtorId = 1,
                    StayTypeId = 2,
                    PropertyTypeId = 2,
                    CategoryId = 4,
                    AllowsChildren = true,
                    ProvidesCribs = false,
                    AllowsPets = false,
                    BathroomsCount = 1,
                    CheckInFrom = new TimeSpan(13,0,0),
                    CheckInTo = new TimeSpan(21,0,0),
                    CheckOutFrom = new TimeSpan(7,0,0),
                    CheckOutTo = new TimeSpan(11,0,0),
                    AcceptLongBookings = true,
                    BookingDateOption = "AllYear",
                    PhotoUrls = new[]
                    {
                        "images/listings/11-1.jpg",
                        "images/listings/11-2.jpg",
                        "images/listings/11-3.jpg",
                        "images/listings/11-4.jpg",
                        "images/listings/11-5.jpg",
                        "images/listings/11-6.jpg",
                        "images/listings/11-7.jpg"
                    },
                    Bedrooms = new[]
                    {
                        new { BedsCount = 1, RoomType = "Спальня" },
                        new { BedsCount = 1, RoomType = "Вітальня" }
                    },
                    AvailabilityDays = new[] { 0, 7 },
                    AmenitiesIds = new List<int> { 2, 5, 6 }
                },

                new
                {
                    Title = "Квартира біля центру у Вінниці",
                    Description = "Сучасна квартира в центрі Вінниці з прекрасним виглядом на Південний Буг. Апартаменти мають простору спальню, вітальню та кухню-студію. Вікна виходять на набережну, поруч парк та набережна Рошен. Це чудове місце для відпочинку у місті, але з можливістю прогулянок біля річки. Квартира обладнана кондиціонером, телевізором, пральною машиною та швидкісним інтернетом.",
                    CountryName = "Україна",
                    RegionName = "Вінницька",
                    CityName = "Вінниця",
                    Street = "Вулиця Соборна",
                    ZipCode = "21000",
                    ApartmentInfo = "5 поверх",
                    Latitude = 49.2331,
                    Longitude = 28.4682,
                    Size = 55f,
                    GuestsCount = 3,
                    PricePerDay = 2700m,
                    RealtorId = 4,
                    StayTypeId = 1,
                    PropertyTypeId = 2,
                    CategoryId = 4,
                    AllowsChildren = true,
                    ProvidesCribs = true,
                    AllowsPets = false,
                    BathroomsCount = 1,
                    CheckInFrom = new TimeSpan(14,0,0),
                    CheckInTo = new TimeSpan(22,0,0),
                    CheckOutFrom = new TimeSpan(8,0,0),
                    CheckOutTo = new TimeSpan(12,0,0),
                    AcceptLongBookings = true,
                    BookingDateOption = "AllYear",
                    PhotoUrls = new[]
                    {
                        "images/listings/12-1.jpg",
                        "images/listings/12-2.jpg",
                        "images/listings/12-3.jpg",
                        "images/listings/12-4.jpg",
                        "images/listings/12-5.jpg",
                        "images/listings/12-6.jpg",
                        "images/listings/12-7.jpg"
                    },
                    Bedrooms = new[]
                    {
                        new { BedsCount = 1, RoomType = "Спальня" },
                        new { BedsCount = 1, RoomType = "Вітальня" }
                    },
                    AvailabilityDays = new[] { 0, 7 },
                    AmenitiesIds = new List<int> { 1, 3, 4, 7 }
                },


            };

            foreach (var item in listingsData)
            {
                var country = await _listingService.GetOrCreateCountryAsync(item.CountryName);
                var region = await _listingService.GetOrCreateRegionAsync(item.RegionName, country.Id);
                var city = await _listingService.GetOrCreateCityAsync(item.CityName, region.Id, item.Latitude, item.Longitude);
                var address = await _listingService.GetOrCreateAddressAsync(
                    item.Street, item.ZipCode, item.ApartmentInfo, city.Id, item.Latitude, item.Longitude);

                var existsListing = await _listingRepository.AnyAsync(l =>
                    l.Title == item.Title && l.AddressId == address.Id);

                if (existsListing)
                    continue;


                var listing = new Listing
                {
                    Title = item.Title,
                    Description = item.Description,
                    AddressId = address.Id,
                    Latitude = item.Latitude,
                    Longitude = item.Longitude,
                    Size = item.Size,
                    GuestsCount = item.GuestsCount,
                    PricePerDay = item.PricePerDay,
                    RealtorId = item.RealtorId,
                    StayTypeId = item.StayTypeId,
                    PropertyTypeId = item.PropertyTypeId,
                    CategoryId = item.CategoryId,
                    AllowsChildren = item.AllowsChildren,
                    ProvidesCribs = item.ProvidesCribs,
                    AllowsPets = item.AllowsPets,
                    BathroomsCount = item.BathroomsCount,
                    CheckInFrom = item.CheckInFrom,
                    CheckInTo = item.CheckInTo,
                    CheckOutFrom = item.CheckOutFrom,
                    CheckOutTo = item.CheckOutTo,
                    AcceptLongBookings = item.AcceptLongBookings,
                    BookingDateOption = item.BookingDateOption,
                    CreatedAt = DateTime.UtcNow,
                    AvailableFrom = DateTime.UtcNow.Date
                };

                foreach (var url in item.PhotoUrls)
                {
                    listing.Photos.Add(new ListingPhoto { Url = url });
                }

                foreach (var bed in item.Bedrooms)
                {
                    listing.Bedrooms.Add(new ListingBedrooms
                    {
                        BedsCount = bed.BedsCount,
                        RoomType = bed.RoomType
                    });
                }

                foreach (var daysOffset in item.AvailabilityDays)
                {
                    var from = DateTime.UtcNow.Date.AddDays(daysOffset);
                    var to = from.AddDays(7);
                    listing.ListingAvailabilities.Add(new ListingAvailability
                    {
                        AvailableFrom = from,
                        AvailableTo = to
                    });
                }

                await _listingRepository.AddAsync(listing);
                await _listingRepository.SaveAsync();

                foreach (var amenityId in item.AmenitiesIds)
                {
                    var existsAmenity = await _listingAmenitiesRepository.AnyAsync(la =>
                        la.ListingId == listing.Id && la.AmenitiesId == amenityId);

                    if (!existsAmenity)
                    {
                        var listingAmenity = new ListingAmenities
                        {
                            ListingId = listing.Id,
                            AmenitiesId = amenityId
                        };
                        await _listingAmenitiesRepository.AddAsync(listingAmenity);
                    }
                }

                await _listingAmenitiesRepository.SaveAsync();
            }
        }
    }
}
