using System.Collections.ObjectModel;
using MedInfoSystem.App.Models;

namespace MedInfoSystem.App.Services;

public static class MockMedicalData
{
    public static ObservableCollection<DashboardMetric> GetMetrics(UserRole role)
    {
        return role switch
        {
            UserRole.Registrar => new ObservableCollection<DashboardMetric>
            {
                new("Пациентов сегодня", "42", "зарегистрировано и записано", "#0F766E"),
                new("Ожидают отметки", "9", "нужно подтвердить прибытие", "#B45309"),
                new("Свободных слотов", "31", "по всем специалистам", "#2563EB"),
                new("Дубли к проверке", "3", "совпадения ФИО и даты", "#B91C1C")
            },
            UserRole.Doctor => new ObservableCollection<DashboardMetric>
            {
                new("Приемов сегодня", "18", "в текущем расписании", "#0F766E"),
                new("Пациенты прибыли", "6", "можно начинать прием", "#2563EB"),
                new("Черновиков", "4", "требуют завершения", "#B45309"),
                new("Заключений", "11", "готово к печати", "#475569")
            },
            _ => new ObservableCollection<DashboardMetric>
            {
                new("Активных пользователей", "126", "учетные записи сотрудников", "#0F766E"),
                new("Ролей", "7", "включая расширенные роли", "#2563EB"),
                new("Событий аудита", "384", "за текущие сутки", "#475569"),
                new("Справочников", "14", "поддерживаются администратором", "#B45309")
            }
        };
    }

    public static ObservableCollection<DashboardAction> GetRoleActions(UserRole role)
    {
        return role switch
        {
            UserRole.Registrar => new ObservableCollection<DashboardAction>
            {
                new("registrar", "Открыть регистратуру", "Поиск пациента, создание карты, отметка прибытия."),
                new("appointments", "Записать на прием", "Подбор специальности, врача, даты и свободного слота."),
                new("patient-card", "Карточка пациента", "Демография, документы, контакты и история посещений.")
            },
            UserRole.Doctor => new ObservableCollection<DashboardAction>
            {
                new("doctor", "Открыть прием", "Очередь пациентов и расписание на текущий день."),
                new("medical-record", "Создать медзапись", "Жалобы, анамнез, осмотр, диагноз и рекомендации."),
                new("patient-card", "Открыть ЭМК", "Карточка пациента и история обращений.")
            },
            _ => new ObservableCollection<DashboardAction>
            {
                new("admin", "Администрирование", "Пользователи, роли, справочники, аудит и настройки."),
                new("appointments", "Расписание", "Контроль врачей, кабинетов, рабочих дней и слотов."),
                new("patient-card", "Просмотр карточки", "Доступ для поддержки без редактирования медицинских записей.")
            }
        };
    }

    public static ObservableCollection<PatientSummary> GetPatients()
    {
        return new ObservableCollection<PatientSummary>
        {
            new("P-000145", "Иванов Сергей Петрович", new DateTime(1984, 3, 12), "+7 913 220-18-44", "ОМС 7042 4410 9021", "Совпадений не найдено"),
            new("P-000146", "Соколова Анна Игоревна", new DateTime(1992, 8, 4), "+7 913 718-90-10", "ОМС 7042 1130 0092", "Проверить прежнюю фамилию"),
            new("P-000147", "Кузнецов Олег Андреевич", new DateTime(1971, 11, 26), "+7 913 004-14-88", "ОМС 7042 7701 6433", "Возможный дубль по телефону"),
            new("P-000148", "Морозова Елена Викторовна", new DateTime(2001, 1, 19), "+7 913 450-27-51", "ОМС 7042 9412 1184", "Совпадений не найдено")
        };
    }

    public static ObservableCollection<AppointmentSlot> GetTodayAppointments()
    {
        var today = DateTime.Today;

        return new ObservableCollection<AppointmentSlot>
        {
            new(today.AddHours(8), today.AddHours(8).AddMinutes(20), "Иванов Сергей Петрович", "P-000145", "Орлова Н. В.", "Терапевт", "203", "Прибыл"),
            new(today.AddHours(8).AddMinutes(20), today.AddHours(8).AddMinutes(40), "Соколова Анна Игоревна", "P-000146", "Орлова Н. В.", "Терапевт", "203", "Записан"),
            new(today.AddHours(9), today.AddHours(9).AddMinutes(30), "Кузнецов Олег Андреевич", "P-000147", "Зайцев Д. М.", "Кардиолог", "314", "На приеме"),
            new(today.AddHours(10), today.AddHours(10).AddMinutes(20), "Морозова Елена Викторовна", "P-000148", "Беляева М. С.", "Невролог", "118", "Завершен")
        };
    }

    public static ObservableCollection<AppointmentSlot> GetScheduleSlots()
    {
        var today = DateTime.Today;

        return new ObservableCollection<AppointmentSlot>
        {
            new(today.AddHours(11), today.AddHours(11).AddMinutes(20), "", "", "Орлова Н. В.", "Терапевт", "203", "Свободен"),
            new(today.AddHours(11).AddMinutes(20), today.AddHours(11).AddMinutes(40), "", "", "Орлова Н. В.", "Терапевт", "203", "Свободен"),
            new(today.AddHours(12), today.AddHours(12).AddMinutes(30), "Петрова Мария Алексеевна", "P-000102", "Зайцев Д. М.", "Кардиолог", "314", "Записан"),
            new(today.AddHours(12).AddMinutes(30), today.AddHours(13), "", "", "Зайцев Д. М.", "Кардиолог", "314", "Свободен"),
            new(today.AddHours(14), today.AddHours(14).AddMinutes(20), "", "", "Беляева М. С.", "Невролог", "118", "Заблокирован")
        };
    }

    public static ObservableCollection<PatientVisit> GetPatientVisits()
    {
        return new ObservableCollection<PatientVisit>
        {
            new(DateTime.Today.AddDays(-21), "Орлова Н. В.", "Первичный прием терапевта", "Завершена"),
            new(DateTime.Today.AddDays(-12), "Зайцев Д. М.", "Контроль ЭКГ", "Завершена"),
            new(DateTime.Today, "Орлова Н. В.", "Повторный прием", "Черновик")
        };
    }

    public static ObservableCollection<PatientDocument> GetPatientDocuments()
    {
        return new ObservableCollection<PatientDocument>
        {
            new("Паспорт", "6904 445120", "УМВД России"),
            new("Полис ОМС", "7042 4410 9021", "ТФОМС"),
            new("СНИЛС", "112-233-445 95", "СФР")
        };
    }

    public static ObservableCollection<UserAccount> GetUsers()
    {
        return new ObservableCollection<UserAccount>
        {
            new("registrar01", "Павлова Ирина Сергеевна", UserRole.Registrar, "Активен", DateTime.Now.AddHours(-2)),
            new("doctor.orlova", "Орлова Наталья Викторовна", UserRole.Doctor, "Активен", DateTime.Now.AddMinutes(-35)),
            new("doctor.zaitsev", "Зайцев Дмитрий Михайлович", UserRole.Doctor, "Активен", DateTime.Now.AddDays(-1)),
            new("admin", "Системный администратор", UserRole.Administrator, "Активен", DateTime.Now.AddMinutes(-12))
        };
    }

    public static ObservableCollection<AuditEvent> GetAuditEvents()
    {
        return new ObservableCollection<AuditEvent>
        {
            new(DateTime.Now.AddMinutes(-8), "admin", "Изменение роли", "doctor.zaitsev", "Успешно"),
            new(DateTime.Now.AddMinutes(-18), "registrar01", "Отметка прибытия", "P-000145", "Успешно"),
            new(DateTime.Now.AddMinutes(-27), "doctor.orlova", "Сохранение черновика", "Прием P-000145", "Успешно"),
            new(DateTime.Now.AddMinutes(-41), "registrar01", "Поиск пациента", "Соколова", "Успешно")
        };
    }

    public static ObservableCollection<DictionaryStat> GetDictionaryStats()
    {
        return new ObservableCollection<DictionaryStat>
        {
            new("Специальности", "18 записей", "сегодня"),
            new("Кабинеты", "42 записи", "вчера"),
            new("Шаблоны медзаписей", "25 записей", "2 дня назад"),
            new("Причины отмены приема", "9 записей", "5 дней назад")
        };
    }

    public static ObservableCollection<MedicalRecordSection> GetMedicalRecordSections()
    {
        return new ObservableCollection<MedicalRecordSection>
        {
            new("Жалобы", "Слабость, периодические головные боли, повышение температуры до 37.4."),
            new("Анамнез", "Симптомы сохраняются третий день. Самостоятельно принимал жаропонижающее."),
            new("Объективный статус", "Состояние удовлетворительное. Кожные покровы обычной окраски. Дыхание везикулярное."),
            new("Диагноз", "ОРВИ, легкое течение."),
            new("Назначения", "Общий анализ крови, симптоматическая терапия, питьевой режим."),
            new("Рекомендации", "Повторный прием при ухудшении состояния или сохранении температуры более трех дней.")
        };
    }
}
