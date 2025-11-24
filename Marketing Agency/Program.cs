using Microsoft.EntityFrameworkCore;
using Marketing_Agency.Context;
using Marketing_Agency.Data;
using Marketing_Agency.Services;

var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
optionsBuilder.UseSqlServer("Server=localhost;Database=MarketingAgencyDb;Trusted_Connection=true;TrustServerCertificate=true;");
using (var context = new AppDbContext(optionsBuilder.Options))
{
    System.Console.OutputEncoding = System.Text.Encoding.UTF8;
    
    // Створюємо БД, якщо вона не існує
    context.Database.EnsureCreated();

    // Ініціалізуємо тестові дані
    DbInitializer.Initialize(context);

    // Ініціалізуємо сервіси
    var clientService = new ClientQueryService(context);
    var campaignService = new CampaignQueryService(context);
    var taskService = new TaskQueryService(context);
    var creativeService = new CreativeQueryService(context);
    var teamMemberService = new TeamMemberQueryService(context);
    var budgetService = new BudgetQueryService(context);
    var approvalService = new ApprovalQueryService(context);
    var blockerService = new BlockerQueryService(context);
    var performanceService = new PerformanceReportQueryService(context);

    Console.WriteLine("\n СИСТЕМА УПРАВЛІННЯ МАРКЕТИНГОВОЮ АГЕНЦІЄЮ \n");

    // 1. КЛІЄНТИ
    Console.WriteLine("1. КЛІЄНТИ");
    var allClients = clientService.GetAllClients();
    Console.WriteLine($"Всього клієнтів у системі: {allClients.Count}\n");
    
    foreach (var client in allClients)
    {
        Console.WriteLine($"Клієнт ID: {client.Id}");
        Console.WriteLine($"  Назва компанії: {client.CompanyName}");
        Console.WriteLine($"  Контактна особа: {client.ContactPerson}");
        Console.WriteLine($"  Email: {client.Email}");
        Console.WriteLine($"  Телефон: {client.Phone}");
        Console.WriteLine($"  Галузь: {client.Industry}");
        Console.WriteLine($"  Рівень пріоритету: {client.PriorityLevel}");
        Console.WriteLine($"  Кількість кампаній: {client.Campaigns.Count}");
        Console.WriteLine();
    }

    // 2. АКТИВНІ КАМПАНІЇ
    Console.WriteLine("\n2. АКТИВНІ КАМПАНІЇ");
    var activeCampaigns = campaignService.GetActiveCampaigns();
    Console.WriteLine($"Активних кампаній: {activeCampaigns.Count}\n");
    
    foreach (var campaign in activeCampaigns)
    {
        Console.WriteLine($"Кампанія ID: {campaign.Id}");
        Console.WriteLine($"  Назва: {campaign.Name}");
        Console.WriteLine($"  Клієнт: {campaign.Client?.CompanyName}");
        Console.WriteLine($"  Бюджет: {campaign.Budget:N0} UAH");
        Console.WriteLine($"  Дата початку: {campaign.StartDate:dd.MM.yyyy}");
        Console.WriteLine($"  Дата завершення: {campaign.EndDate:dd.MM.yyyy}");
        Console.WriteLine($"  Статус: {campaign.Status}");
        Console.WriteLine($"  Мета: {campaign.Goal}");
        Console.WriteLine();
    }

    // 3. ЗАВДАННЯ
    Console.WriteLine("\n3. МАРКЕТИНГОВІ ЗАВДАННЯ");
    var allTasks = taskService.GetAllTasks();
    Console.WriteLine($"Всього завдань: {allTasks.Count}\n");
    
    foreach (var task in allTasks)
    {
        Console.WriteLine($"Завдання ID: {task.Id}");
        Console.WriteLine($"  Назва: {task.Name}");
        Console.WriteLine($"  Кампанія: {task.Campaign?.Name}");
        Console.WriteLine($"  Призначено: {task.AssignedTo?.FullName} ({task.AssignedTo?.Role})");
        Console.WriteLine($"  Крайній термін: {task.Deadline:dd.MM.yyyy}");
        Console.WriteLine($"  Пріоритет: {task.Priority}");
        Console.WriteLine($"  Статус: {task.Status}");
        Console.WriteLine();
    }

    // 4. КРЕАТИВИ
    Console.WriteLine("\n4. КРЕАТИВНІ МАТЕРІАЛИ");
    var allCreatives = creativeService.GetAllCreatives();
    Console.WriteLine($"Всього креативів: {allCreatives.Count}\n");
    
    foreach (var creative in allCreatives)
    {
        var legalStatus = creative.LegalCheckIndicator ? "Пройдена" : "Потребує перевірки";
        Console.WriteLine($"Креатив ID: {creative.Id}");
        Console.WriteLine($"  Файл: {creative.FileName}");
        Console.WriteLine($"  Формат: {creative.ContentFormat}");
        Console.WriteLine($"  Версія: {creative.Version}");
        Console.WriteLine($"  Статус затвердження: {creative.ApprovalStatus}");
        Console.WriteLine($"  Правова перевірка: {legalStatus}");
        Console.WriteLine($"  Кампанія: {creative.Campaign?.Name}");
        Console.WriteLine();
    }

    // 5. ЧЛЕНИ КОМАНДИ
    Console.WriteLine("\n5. ЧЛЕНИ КОМАНДИ");
    var activeMembers = teamMemberService.GetActiveTeamMembers();
    Console.WriteLine($"Активних членів команди: {activeMembers.Count}\n");
    
    foreach (var member in activeMembers)
    {
        Console.WriteLine($"Член команди ID: {member.Id}");
        Console.WriteLine($"  Ім'я: {member.FullName}");
        Console.WriteLine($"  Посада: {member.Position}");
        Console.WriteLine($"  Роль: {member.Role}");
        Console.WriteLine($"  Email: {member.ContactEmail}");
        Console.WriteLine($"  Телефон: {member.ContactPhone}");
        Console.WriteLine($"  Рівень доступу: {member.AccessLevel}");
        Console.WriteLine($"  Статус: {(member.IsActive ? "Активний" : "Неактивний")}");
        Console.WriteLine();
    }

    // 6. БЮДЖЕТИ
    Console.WriteLine("\n6. БЮДЖЕТИ КАМПАНІЙ");
    var allBudgets = budgetService.GetAllBudgets();
    Console.WriteLine($"Всього бюджетів: {allBudgets.Count}\n");
    
    foreach (var budget in allBudgets)
    {
        var percentSpent = budget.TotalAmount > 0 ? (budget.SpentAmount / budget.TotalAmount) * 100 : 0;
        Console.WriteLine($"Бюджет ID: {budget.Id}");
        Console.WriteLine($"  Кампанія: {budget.Campaign?.Name}");
        Console.WriteLine($"  Загальний бюджет: {budget.TotalAmount:N0} {budget.Currency}");
        Console.WriteLine($"  Витрачено: {budget.SpentAmount:N0} {budget.Currency}");
        Console.WriteLine($"  Залишилось: {budget.RemainingAmount:N0} {budget.Currency}");
        Console.WriteLine($"  Витрачено відсотків: {percentSpent:F2}%");
        Console.WriteLine($"  Період: {budget.BudgetPeriodStart:dd.MM.yyyy} - {budget.BudgetPeriodEnd:dd.MM.yyyy}");
        Console.WriteLine();
    }

    // 7. ЗАТВЕРДЖЕННЯ
    Console.WriteLine("\n7. ЗАТВЕРДЖЕННЯ КОНТЕНТУ");
    var allApprovals = approvalService.GetAllApprovals();
    Console.WriteLine($"Всього затверджень: {allApprovals.Count}\n");
    
    foreach (var approval in allApprovals)
    {
        Console.WriteLine($"Затвердження ID: {approval.Id}");
        Console.WriteLine($"  Тип об'єкту: {approval.ObjectType}");
        Console.WriteLine($"  Етапи: {approval.ApprovalStages}");
        Console.WriteLine($"  Поточний статус: {approval.CurrentStatus}");
        Console.WriteLine($"  Коментарі: {approval.Comments}");
        Console.WriteLine($"  Дата оновлення: {approval.LastUpdated:dd.MM.yyyy HH:mm:ss}");
        Console.WriteLine($"  Кампанія: {approval.Campaign?.Name}");
        Console.WriteLine($"  Креатив: {approval.Creative?.FileName}");
        Console.WriteLine();
    }

    // 8. БЛОКЕРИ
    Console.WriteLine("\n8. БЛОКЕРИ ТА ПЕРЕШКОДИ");
    var allBlockers = blockerService.GetAllBlockers();
    Console.WriteLine($"Всього блокерів: {allBlockers.Count}\n");
    
    foreach (var blocker in allBlockers)
    {
        var resolvedInfo = blocker.ResolvedDate.HasValue 
            ? $"Вирішено: {blocker.ResolvedDate:dd.MM.yyyy}" 
            : "Ще не вирішено";
        
        Console.WriteLine($"Блокер ID: {blocker.Id}");
        Console.WriteLine($"  Опис: {blocker.Description}");
        Console.WriteLine($"  Статус: {blocker.BlockerStatus}");
        Console.WriteLine($"  Дата створення: {blocker.CreatedDate:dd.MM.yyyy}");
        Console.WriteLine($"  {resolvedInfo}");
        Console.WriteLine($"  Відповідальний: {blocker.ResponsibleTeamMember?.FullName}");
        Console.WriteLine($"  Кампанія: {blocker.Campaign?.Name}");
        Console.WriteLine($"  Завдання: {blocker.MarketingTask?.Name ?? "Не пов'язано"}");
        Console.WriteLine();
    }

    // 9. ЗВІТИ效ЕКТИВНОСТІ
    Console.WriteLine("\n9. ЗВІТИ ПРО ЕФЕКТИВНІСТЬ");
    var allReports = performanceService.GetAllReports();
    Console.WriteLine($"Всього звітів: {allReports.Count}\n");
    
    foreach (var report in allReports)
    {
        Console.WriteLine($"Звіт ID: {report.Id}");
        Console.WriteLine($"  Період: {report.ReportPeriodStart:dd.MM.yyyy} - {report.ReportPeriodEnd:dd.MM.yyyy}");
        Console.WriteLine($"  Ключові метрики: {report.KeyMetrics}");
        Console.WriteLine($"  Досягнуті результати: {report.AchievedResults}");
        Console.WriteLine($"  Рекомендації: {report.Recommendations}");
        Console.WriteLine($"  Дата генерування: {report.GeneratedDate:dd.MM.yyyy}");
        Console.WriteLine($"  Кампанія: {report.Campaign?.Name}");
        Console.WriteLine($"  Креатив: {report.Creative?.FileName ?? "Не пов'язано"}");
        Console.WriteLine();
    }

    // ЗАГАЛЬНА СТАТИСТИКА
    Console.WriteLine("\n ЗАГАЛЬНА СТАТИСТИКА СИСТЕМИ ");
    Console.WriteLine($"Клієнтів: {allClients.Count}");
    Console.WriteLine($"Активних кампаній: {activeCampaigns.Count}");
    Console.WriteLine($"Завдань: {allTasks.Count}");
    Console.WriteLine($"Креативів: {allCreatives.Count}");
    Console.WriteLine($"Активних членів команди: {activeMembers.Count}");
    Console.WriteLine($"Бюджетів: {allBudgets.Count}");
    Console.WriteLine($"Затверджень: {allApprovals.Count}");
    Console.WriteLine($"Блокерів: {allBlockers.Count}");
    Console.WriteLine($"Звітів про ефективність: {allReports.Count}");
    
    var totalBudget = allBudgets.Sum(b => b.TotalAmount);
    var totalSpent = allBudgets.Sum(b => b.SpentAmount);
    var totalRemaining = allBudgets.Sum(b => b.RemainingAmount);
    
    Console.WriteLine($"\nЗагальний бюджет всіх кампаній: {totalBudget:N0} UAH");
    Console.WriteLine($"Загальні витрати: {totalSpent:N0} UAH");
    Console.WriteLine($"Загальний залишок: {totalRemaining:N0} UAH");
    

}
