using MediatR;
using MonfernoRingItems.DataContext;
using MonfernoRingItems.Entities;
using MonfernoRingItems.Models.Transaction;
using MonfernoRingItems.Models.TransactionEntry;
using MonfernoRingItems.Repository.Interface;
using TransactionEntity = MonfernoRingItems.Entities.Transaction;
namespace MonfernoRingItems.Features.Transaction.SendBalance
{
    public class SendBalanceCommandHandler : IRequestHandler<SendBalanceCommand, SendBalanceResponse?>
    {
        private readonly AppDbContext _context;
        private readonly IBalanceRepository _balanceRepository;
        private readonly ITransactionRespository _transactionRepository;
        private readonly ITransactionEntryRepository _transactionEntryRepository;

        public SendBalanceCommandHandler(IBalanceRepository balanceRepository, ITransactionRespository transactionRepository, ITransactionEntryRepository transactionEntryRepository, AppDbContext context)
        {
            _balanceRepository = balanceRepository;
            _transactionRepository = transactionRepository;
            _transactionEntryRepository = transactionEntryRepository;
            _context = context;
        }


        public async Task<SendBalanceResponse?> Handle(SendBalanceCommand request, CancellationToken ct)
        {
            if (request.Dto.Ammount <= 0) throw new Exception("Invalid amount");
            //TransactionEntity? transactionResult = null;
            await using var transaction = await _context.Database.BeginTransactionAsync(ct);

            try
            {
                //var balance = await _balanceRepository.GetBalance(request.Dto.BalanceId,request.Dto.SenderId);

                //if (balance == null) throw new Exception("Bank Id is invalid");
                //if (balance < request.Dto.Ammount) throw new Exception("Insufficient Ammount");


                //Salah Ngambil
                var sender = await _balanceRepository.GetById(request.Dto.SenderBalanceId, request.Dto.senderId, ct);
                if (sender == null) throw new Exception("Sender Id is invalid");
                if (sender.BalanceAmount < request.Dto.Ammount) throw new Exception("Insufficient Ammount");

                var reciever = await _balanceRepository.GetById(request.Dto.RecieverBalanceId, request.Dto.recieverId, ct);
                if (reciever == null) throw new Exception("Reciever Id is invalid");

                var transactionResult = await _transactionRepository.Create(
                    new TransactionRequestDTO
                    {
                        Title = request.Dto.Title,
                        Description = request.Dto.Description,
                        Ammount = request.Dto.Ammount,
                        Status = TransactionStatus.Success,
                        RecieverId = reciever.UserId,
                        SenderId = sender.UserId,
                    }
                    ,ct);
                if (transactionResult == null) throw new Exception("Transaction Failed");

                sender.BalanceAmount -= request.Dto.Ammount;
                var transactionEntrySender = await _transactionEntryRepository.Create(
                    new TransactionEntryRequestDTO
                    {
                        Ammount = request.Dto.Ammount,
                        Type = EntryType.Debit,//Placeholder Debit Sementara HANDLED
                        TransactionId = transactionResult.Id,
                        BalanceId = sender.Id,
                        //Kasih / Give (butuh ga nanti Migrate db lagi?) , ANS : sudah dihandle Debit Cred
                    }
                    , ct);

                reciever.BalanceAmount += request.Dto.Ammount;
                var transactionEntryReciever = await _transactionEntryRepository.Create(
                    new TransactionEntryRequestDTO
                    {
                        Ammount = request.Dto.Ammount,
                        Type = EntryType.Credit,//Placeholder Debit Sementara HANDLED
                        TransactionId = transactionResult.Id,
                        BalanceId = reciever.Id,
                        //Kasih / Give (butuh ga nanti Migrate db lagi?), ANS : sudah dihandle Debit Cred
                    }
                    , ct);

                if (transactionEntrySender == null || transactionEntryReciever == null) throw new Exception("Transaction Entry Failed");
                if (request.Dto.SenderBalanceId == request.Dto.RecieverBalanceId) throw new Exception("Cannot transfer to the same balance");

                await _context.SaveChangesAsync(ct);
                await transaction.CommitAsync(ct);

                return new SendBalanceResponse
                {
                    TransactionId = transactionResult.Id,
                    SenderBalanceId = request.Dto.SenderBalanceId,
                    RecieverBalanceId = request.Dto.RecieverBalanceId,
                    Ammount = request.Dto.Ammount,
                    title = request.Dto.Title,
                    description = request.Dto.Description,

                };
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                await transaction.RollbackAsync(ct);
                throw;
            }
            //finally
            //{
            //    Console.WriteLine("Did Transaction Transaction");
            //}

            //return new SendBalanceResponse
            //{
            //    TransactionId = transactionResult.Id,
            //    SenderBalanceId = request.Dto.SenderBalanceId,
            //    RecieverBalanceId = request.Dto.RecieverBalanceId,
            //    Ammount = request.Dto.Ammount,
            //    title = request.Dto.Title,
            //    description = request.Dto.Description,

            //};
        }
    }
}



/*
Bench Press 30 (80) 8Reps
Decline Push Up 15 (80 / 55) 8Reps

Machine Chest Fly 80 8Reps
--

Shoulder Press 65 8Reps
Pike Push 0 8Reps

Lateral Raise 10 12Reps
Single Lateral 11 8Reps

Skull Crushers 15 (37.5) 8Reps
--Body Weight Skull Crushers  

Tricep Bar Pushdown 57 8Reps
--Diamond Push Up 60 12Reps

Dibs 30 8Reps
--Ring Dibs 15 12Reps

Pull Up 10 5Reps WideGrip
Pull Up 15 5Reps NarrowGrip

Barbell Row 25 (70) 7Reps
--Ring Bodyweight row  

Ez Bar Curl 12.5 (32.5) 8Reps
Chin Up 15 5Reps

Dumbell Pullover 25 8Reps
Single Dumbell Pullover 11 15Reps

Dumbell Curl 15 12Reps
Gallon Curl 18 7Reps

Hammer Curl 17.5 8Reps
Preacher Hammer Curl 11 15Reps

Shrugs 30 (70) 12Reps
Gallon Shrugs 18 15Reps

Reverse Peck 55 12Reps
Reverse Dumbell Fly 11 15Reps

Squad 40 (45 / 90) 5Reps
Bulgarian Squad 35 12Reps

Rdl 35 (90) 5Reps
--

Single Leg Extention 24 12Reps
--Sissy Squad

Leg Curl 75 12Reps
--Nordic

Calf Raise 45 (50 / 100) 12Reps
Single Calf raise 51 7Reps

Hanging Leg Raise 0 15Reps
Hanging Leg Raise 0 15Reps
*/
