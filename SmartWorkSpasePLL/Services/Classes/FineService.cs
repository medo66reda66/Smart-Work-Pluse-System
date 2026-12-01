
using Microsoft.AspNetCore.Identity;
using SmartWorkSpaseADL.Entities;
using SmartWorkSpaseADL.Repositories.Interfaces;
using SmartWorkSpasePLL.Services.Interfaces;
using SmartWorkSpasePLL.Utilise;

namespace SmartWorkSpasePLL.Services.Classes
{
    public class FineService :IfineService
    {
        private readonly IRepository<Fine> _repository;
        private readonly IRepository<Card> _cardrepository;
        private readonly ICompanySettingService _companySetting;
        private readonly ICardService _cardService;
        private readonly UserManager<Applicationuser> _userManager;
        private readonly IRepository<Notification> _notification;

        public FineService(IRepository<Fine> repository, IRepository<Card> cardrepository, UserManager<Applicationuser> userManager, ICompanySettingService companySetting, ICardService cardService, IRepository<Notification> notification)
        {
            _repository = repository;
            _cardrepository = cardrepository;
            _companySetting = companySetting;
            _cardService = cardService;
            _userManager = userManager;
            _notification = notification;
        }

        public async Task<List<Fine>> GetAllFine(string userid)
        {
            var AllFine = await _repository.GetAllAsync(e => e.ApplicationUserId == userid);
            if (AllFine == null)
            {
                return null;
            }

            return AllFine;
        }
        public async Task<Fine> GetAllFineByid(string userid, int id)
        {
            var Fine = await _repository.GetByIdAsync(e => e.Id == id && e.ApplicationUserId == userid);
            if (Fine == null)
            {
                return null;
            }

            return Fine;
        }
        private async Task<bool> AddBlueFine(string userid)
        {
            var company = await _companySetting.GetCompanySettingByIdAsync(1);

            var cards = await _cardrepository.GetAllAsync(e =>
                e.ApplicationUserId == userid &&
                e.Status == CardStatus.Active &&
                e.Color == CardColor.Blue);

            if (cards == null || company == null)
                throw new ArgumentException("Card is null OR company is null");

            var blueCards = cards
                .OrderBy(e => e.IssuedAt)
                .ToList();

            if (blueCards.Count >= company.BlueForFine)
            {

                int cardsCount = company.BlueForFine;

                var fine = new Fine
                {
                    ApplicationUserId = userid,
                    BlocksCheckIn = true,
                    Amount = company.BlueFineAmount,
                    DueDate = DateTime.Now,
                    IssuedAt = DateTime.Now,
                    Status = FineStatus.Unpaid,
                    Type = SmartWorkSpaseADL.Entities.Type.Bluecard,
                    PaidAt = false
                };

                _repository.Add(fine);

                foreach (var card in blueCards.Take(cardsCount))
                {
                    card.Status = CardStatus.Settled;
                }

                await _cardrepository.SaveChangesAsync();
                await _repository.SaveChangesAsync();

                await SendFineNotification(userid, fine, cardsCount);
            }

            return true;
        }
        private async Task<bool> AddBlackFine(string userid)
        {
            var company = await _companySetting.GetCompanySettingByIdAsync(1);

            var cards = await _cardrepository.GetAllAsync(e =>
                e.ApplicationUserId == userid &&
                e.Status == CardStatus.Active &&
                e.Color == CardColor.Black);

            if (cards == null || company == null)
                throw new ArgumentException("Card is null OR company is null");

            var blackCards = cards
                .OrderBy(e => e.IssuedAt)
                .ToList();

            if (blackCards.Count >= company.BlackForFine)
            {

                int cardsCount = company.BlackForFine;

                var fine = new Fine
                {
                    ApplicationUserId = userid,
                    BlocksCheckIn = true,
                    Amount = company.BlackFineAmount,
                    DueDate = DateTime.Now,
                    IssuedAt = DateTime.Now,
                    Status = FineStatus.Unpaid,
                    Type = SmartWorkSpaseADL.Entities.Type.Blackcard,
                    PaidAt = false
                };

                _repository.Add(fine);

                foreach (var card in blackCards.Take(cardsCount))
                {
                    card.Status = CardStatus.Settled;
                }
                await _cardrepository.SaveChangesAsync();
                await _repository.SaveChangesAsync();

                await SendFineNotification(userid, fine, cardsCount);
            }

            return true;

        }
        private async Task SendFineNotification(
                string userid,
                Fine fine,
                int cardsCount)
        {
            var hrUsers = await _userManager.GetUsersInRoleAsync(DS.HR_ROLE);

            var user = await _userManager.FindByIdAsync(userid);

            if (user == null)
                throw new ArgumentException("user is null");

            foreach (var item in hrUsers)
            {
                var notif = new Notification
                {
                    ApplicationUserId = item.Id,
                    RelatedUserId = userid,
                    Type = "FineCreated",

                    Message = $"A new {fine.Type} fine has been issued for employee " +
                              $"{user.FullName}. " +
                              $"Fine Amount: {fine.Amount}. " +
                              $"Cards Count: {cardsCount}.",

                    IsRead = false,
                    CreatedAt = DateTime.UtcNow
                };

                _notification.Add(notif);
            }

            await _notification.SaveChangesAsync();
        }

        public async Task<bool> AddFine(string userid)
        {
            await _cardService.settled(userid);

            var blueResult = await AddBlueFine(userid);

            var blackResult = await AddBlackFine(userid);

            return blueResult && blackResult;
        }

        public async Task<bool> PaidFine(string userid)
        {
            var unpaidfine = await _repository.GetByIdAsync(e =>
                e.ApplicationUserId == userid &&
                e.Status == FineStatus.Unpaid);

            if (unpaidfine == null)
                return false;

            var user = await _userManager.FindByIdAsync(userid);

            if (user == null)
                throw new ArgumentException("user is null");

            unpaidfine.Status = FineStatus.Paid;
            unpaidfine.PaidAt = true;
            unpaidfine.BlocksCheckIn = false;

            await _repository.SaveChangesAsync();

            var hrUsers = await _userManager.GetUsersInRoleAsync(DS.HR_ROLE);

            foreach (var item in hrUsers)
            {
                var notif = new Notification
                {
                    ApplicationUserId = item.Id,
                    RelatedUserId = userid,
                    Type = "FinePaid",

                    Message = $"Fine Paid Successfully! " +
                              $"Employee: {user.FullName}. " +
                              $"Fine Type: {unpaidfine.Type}. " +
                              $"Fine Amount: {unpaidfine.Amount}. " +
                              $"Status: Paid.",

                    IsRead = false,
                    CreatedAt = DateTime.UtcNow
                };

                _notification.Add(notif);
            }

            await _notification.SaveChangesAsync();

            return true;
        }
        private async Task<Notification> SendFineWarningNotification(
            string userid,
            CardColor color,
            int currentCards,
            int fineLimit)
        {
            var user = await _userManager.FindByIdAsync(userid);

            if (user == null)
                throw new ArgumentException("User not found");

            int remainingCards = fineLimit - currentCards;

            var notification = new Notification
            {
                ApplicationUserId = userid,
                RelatedUserId = userid,
                Type = "FineWarning",

                Message = $"Warning! You have {currentCards} {color} cards " +
                          $"out of {fineLimit}. " +
                          $"Only {remainingCards} cards left before a fine is issued.",

                IsRead = false,
                CreatedAt = DateTime.UtcNow
            };

            _notification.Add(notification);

            await _notification.SaveChangesAsync();

            return notification;
        }
        public async Task<Notification> CheckFineWarning(string userid)
        {
            var company = await _companySetting.GetCompanySettingByIdAsync(1);

            if (company == null)
                throw new ArgumentException("Company settings not found");

            var blueCards = await _cardrepository.GetAllAsync(e =>
                e.ApplicationUserId == userid &&
                e.Status == CardStatus.Active &&
                e.Color == CardColor.Blue);

            var blackCards = await _cardrepository.GetAllAsync(e =>
                e.ApplicationUserId == userid &&
                e.Status == CardStatus.Active &&
                e.Color == CardColor.Black);

            int blueCount = blueCards?.Count() ?? 0;
            int blackCount = blackCards?.Count() ?? 0;

            // Blue warning
            if (blueCount >= company.BlueForFine - 10 && blueCount < company.BlueForFine)
            {
              return await SendFineWarningNotification(
                    userid,
                    CardColor.Blue,
                    blueCount,
                    company.BlueForFine);
            }

            // Black warning
            if (blackCount == company.BlackForFine - 5 && blueCount < company.BlackForFine)
            {
               return await SendFineWarningNotification(
                    userid,
                    CardColor.Black,
                    blackCount,
                    company.BlackForFine);
            }

            return null;
        }

    }
}
