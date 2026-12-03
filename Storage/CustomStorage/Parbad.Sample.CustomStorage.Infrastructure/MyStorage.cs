using Parbad.Storage.Abstractions;
using Parbad.Storage.Abstractions.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Parbad.Sample.CustomStorage.Infrastructure;

/// <summary>
/// A sample storage that keeps the payments and transactions in memory, just for presentation.
/// A real storage saves them in a database; see the XML documentation of <see cref="IStorage"/> for each member.
/// <para>
/// The data is stored as copies, so a caller can never change a stored record without saving it, and every access
/// is synchronized with a lock. <see cref="TryCompletePaymentAsync"/> must be atomic: in a database, use a conditional
/// UPDATE (... WHERE status = ...) or a transaction.
/// </para>
/// </summary>
public class MyStorage : IStorage
{
    private static readonly object SyncRoot = new();
    private static readonly List<Payment> StaticPayments = new();
    private static readonly List<Transaction> StaticTransactions = new();

    public Task CreatePaymentAsync(Payment payment, CancellationToken cancellationToken = default)
    {
        lock (SyncRoot)
        {
            payment.Id = StaticPayments.Count == 0 ? 1 : StaticPayments.Max(model => model.Id) + 1;

            StaticPayments.Add(Copy(payment));
        }

        return Task.CompletedTask;
    }

    public Task UpdatePaymentAsync(Payment payment, CancellationToken cancellationToken = default)
    {
        lock (SyncRoot)
        {
            var index = StaticPayments.FindIndex(model => model.Id == payment.Id);

            if (index < 0) throw new InvalidOperationException($"No payment with the id {payment.Id} exists.");

            StaticPayments[index] = Copy(payment);
        }

        return Task.CompletedTask;
    }

    public Task DeletePaymentAsync(Payment payment, CancellationToken cancellationToken = default)
    {
        lock (SyncRoot)
        {
            StaticPayments.RemoveAll(model => model.Id == payment.Id);
        }

        return Task.CompletedTask;
    }

    public Task CreateTransactionAsync(Transaction transaction, CancellationToken cancellationToken = default)
    {
        lock (SyncRoot)
        {
            transaction.Id = StaticTransactions.Count == 0 ? 1 : StaticTransactions.Max(model => model.Id) + 1;

            StaticTransactions.Add(Copy(transaction));
        }

        return Task.CompletedTask;
    }

    public Task UpdateTransactionAsync(Transaction transaction, CancellationToken cancellationToken = default)
    {
        lock (SyncRoot)
        {
            var index = StaticTransactions.FindIndex(model => model.Id == transaction.Id);

            if (index < 0) throw new InvalidOperationException($"No transaction with the id {transaction.Id} exists.");

            StaticTransactions[index] = Copy(transaction);
        }

        return Task.CompletedTask;
    }

    public Task DeleteTransactionAsync(Transaction transaction, CancellationToken cancellationToken = default)
    {
        lock (SyncRoot)
        {
            StaticTransactions.RemoveAll(model => model.Id == transaction.Id);
        }

        return Task.CompletedTask;
    }

    public Task<Payment?> GetPaymentByTrackingNumberAsync(long trackingNumber, CancellationToken cancellationToken = default)
    {
        lock (SyncRoot)
        {
            var record = StaticPayments.SingleOrDefault(payment => payment.TrackingNumber == trackingNumber);

            return Task.FromResult(record == null ? null : Copy(record));
        }
    }

    public Task<Payment?> GetPaymentByTokenAsync(string paymentToken, CancellationToken cancellationToken = default)
    {
        lock (SyncRoot)
        {
            var record = StaticPayments.SingleOrDefault(payment => payment.Token == paymentToken);

            return Task.FromResult(record == null ? null : Copy(record));
        }
    }

    public Task<bool> DoesPaymentExistAsync(long trackingNumber, CancellationToken cancellationToken = default)
    {
        lock (SyncRoot)
        {
            return Task.FromResult(StaticPayments.Any(payment => payment.TrackingNumber == trackingNumber));
        }
    }

    public Task<bool> DoesPaymentExistAsync(string paymentToken, CancellationToken cancellationToken = default)
    {
        lock (SyncRoot)
        {
            return Task.FromResult(StaticPayments.Any(payment => payment.Token == paymentToken));
        }
    }

    public Task<long?> GetLargestTrackingNumberAsync(CancellationToken cancellationToken = default)
    {
        lock (SyncRoot)
        {
            return Task.FromResult(StaticPayments.Count == 0 ? (long?)null : StaticPayments.Max(payment => payment.TrackingNumber));
        }
    }

    public Task<Payment?> FindPaidPaymentByBankReferenceAsync(string gatewayName,
                                                              string bankReference,
                                                              long exceptTrackingNumber,
                                                              CancellationToken cancellationToken = default)
    {
        lock (SyncRoot)
        {
            var record = StaticPayments.FirstOrDefault(payment => payment.IsPaid &&
                                                                  payment.TrackingNumber != exceptTrackingNumber &&
                                                                  string.Equals(payment.GatewayName, gatewayName, StringComparison.OrdinalIgnoreCase) &&
                                                                  payment.BankReference == bankReference);

            return Task.FromResult(record == null ? null : Copy(record));
        }
    }

    public Task<bool> TryCompletePaymentAsync(long paymentId,
                                              PaymentStatus status,
                                              string? transactionCode,
                                              string? bankReference,
                                              CancellationToken cancellationToken = default)
    {
        lock (SyncRoot)
        {
            var record = StaticPayments.SingleOrDefault(payment => payment.Id == paymentId);

            if (record == null) throw new InvalidOperationException($"No payment with the id {paymentId} exists.");

            // A paid payment is never changed; a failed or cancelled payment can only become paid.
            if (record.IsPaid || (record.IsCompleted && status != PaymentStatus.Paid)) return Task.FromResult(false);

            record.Status = status;
            record.TransactionCode = transactionCode;
            record.BankReference = bankReference;

            return Task.FromResult(true);
        }
    }

    public Task<List<Transaction>> GetTransactionsAsync(Payment payment, CancellationToken cancellationToken = default)
    {
        lock (SyncRoot)
        {
            var records = StaticTransactions
                         .Where(transaction => transaction.PaymentId == payment.Id)
                         .Select(Copy)
                         .ToList();

            return Task.FromResult(records);
        }
    }

    private static Payment Copy(Payment payment) => new()
    {
        Id = payment.Id,
        TrackingNumber = payment.TrackingNumber,
        Amount = payment.Amount,
        Token = payment.Token,
        TransactionCode = payment.TransactionCode,
        BankReference = payment.BankReference,
        GatewayName = payment.GatewayName,
        GatewayAccountName = payment.GatewayAccountName,
        Status = payment.Status,
        RefundedAmount = payment.RefundedAmount
    };

    private static Transaction Copy(Transaction transaction) => new()
    {
        Id = transaction.Id,
        Amount = transaction.Amount,
        Type = transaction.Type,
        IsSucceed = transaction.IsSucceed,
        Message = transaction.Message,
        AdditionalData = transaction.AdditionalData,
        PaymentId = transaction.PaymentId
    };
}
