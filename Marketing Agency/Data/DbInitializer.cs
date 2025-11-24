using Marketing_Agency.Context;
using Marketing_Agency.Models;

namespace Marketing_Agency.Data
{
    public class DbInitializer
    {
        public static void Initialize(AppDbContext context)
        {
            // Перевіримо, чи вже існують дані
            if (context.Clients.Any())
            {
                return; // БД вже ініціалізована
            }

            // Створюємо тестові клієнти
            var clients = new Client[]
            {
                new Client
                {
                    CompanyName = "TechCorp",
                    ContactPerson = "John Smith",
                    Phone = "+380501234567",
                    Email = "john@techcorp.com",
                    Industry = "IT",
                    PriorityLevel = 1
                },
                new Client
                {
                    CompanyName = "Marketing Pro",
                    ContactPerson = "Jane Doe",
                    Phone = "+380501234568",
                    Email = "jane@marketingpro.com",
                    Industry = "Marketing",
                    PriorityLevel = 2
                }
            };

            foreach (Client client in clients)
            {
                context.Clients.Add(client);
            }
            context.SaveChanges();

            // Створюємо тестові команди
            var teamMembers = new TeamMember[]
            {
                new TeamMember
                {
                    FullName = "Alex Johnson",
                    Position = "Creative Director",
                    Role = "Designer",
                    ContactPhone = "+380501234569",
                    ContactEmail = "alex@agency.com",
                    AccessLevel = 3,
                    IsActive = true
                },
                new TeamMember
                {
                    FullName = "Maria Garcia",
                    Position = "Project Manager",
                    Role = "Manager",
                    ContactPhone = "+380501234570",
                    ContactEmail = "maria@agency.com",
                    AccessLevel = 2,
                    IsActive = true
                }
            };

            foreach (TeamMember member in teamMembers)
            {
                context.TeamMembers.Add(member);
            }
            context.SaveChanges();

            // Створюємо тестові кампанії
            var campaigns = new Campaign[]
            {
                new Campaign
                {
                    Name = "Summer Campaign 2024",
                    ClientId = 1,
                    Budget = 50000,
                    StartDate = new DateTime(2024, 6, 1),
                    EndDate = new DateTime(2024, 8, 31),
                    Status = "активна",
                    Goal = "підвищення впізнаваності"
                },
                new Campaign
                {
                    Name = "Product Launch Q4",
                    ClientId = 2,
                    Budget = 75000,
                    StartDate = new DateTime(2024, 10, 1),
                    EndDate = new DateTime(2024, 12, 31),
                    Status = "планування",
                    Goal = "генерація лідів"
                }
            };

            foreach (Campaign campaign in campaigns)
            {
                context.Campaigns.Add(campaign);
            }
            context.SaveChanges();

            // Створюємо бюджети
            var budgets = new Budget[]
            {
                new Budget
                {
                    TotalAmount = 50000,
                    SpentAmount = 15000,
                    RemainingAmount = 35000,
                    Currency = "UAH",
                    BudgetPeriodStart = new DateTime(2024, 6, 1),
                    BudgetPeriodEnd = new DateTime(2024, 8, 31),
                    CampaignId = 1
                },
                new Budget
                {
                    TotalAmount = 75000,
                    SpentAmount = 0,
                    RemainingAmount = 75000,
                    Currency = "UAH",
                    BudgetPeriodStart = new DateTime(2024, 10, 1),
                    BudgetPeriodEnd = new DateTime(2024, 12, 31),
                    CampaignId = 2
                }
            };

            foreach (Budget budget in budgets)
            {
                context.Budgets.Add(budget);
            }
            context.SaveChanges();

            // Створюємо креативи
            var creatives = new Creative[]
            {
                new Creative
                {
                    FileName = "summer_banner.png",
                    ContentFormat = "банер",
                    Version = "1.0",
                    ApprovalStatus = "затверджено",
                    LegalCheckIndicator = true,
                    CampaignId = 1
                },
                new Creative
                {
                    FileName = "product_video.mp4",
                    ContentFormat = "відео",
                    Version = "1.0",
                    ApprovalStatus = "на перевірці",
                    LegalCheckIndicator = false,
                    CampaignId = 2
                }
            };

            foreach (Creative creative in creatives)
            {
                context.Creatives.Add(creative);
            }
            context.SaveChanges();

            // Створюємо завдання
            var tasks = new MarketingTask[]
            {
                new MarketingTask
                {
                    Name = "Design campaign materials",
                    CampaignId = 1,
                    AssignedToTeamMemberId = 1,
                    Deadline = new DateTime(2024, 6, 15),
                    Priority = "високий",
                    Status = "завершено"
                },
                new MarketingTask
                {
                    Name = "Prepare presentation",
                    CampaignId = 2,
                    AssignedToTeamMemberId = 2,
                    Deadline = new DateTime(2024, 10, 10),
                    Priority = "середній",
                    Status = "в роботі"
                }
            };

            foreach (MarketingTask task in tasks)
            {
                context.MarketingTasks.Add(task);
            }
            context.SaveChanges();
        }
    }
}
