using CashFlow.Communication.Enums;
using CashFlow.Communication.Requests;
using CashFlow.Communication.Response;

namespace CashFlow.Application.UseCases.Expenses.Register
{
    public  class RegisterExpensesUseCase
    {
        public ResponseRegisterExpenseJson Execute(RequestRegisterExpensesJson request)
        {
            Validate(request);

            return new ResponseRegisterExpenseJson();
        }

        private void Validate(RequestRegisterExpensesJson request)
        { 
            var titleIsEmpty = string.IsNullOrWhiteSpace(request.Title);

            if(titleIsEmpty)
            {
                throw new ArgumentException("The title is required.");
            }

            if(request.Amount <= 0)
            {
                throw new ArgumentException("The amount must be greater than zero.");
            }

            var result = DateTime.Compare(request.Date, DateTime.UtcNow);
            if(result > 0)
            {
                throw new ArgumentException("The payment cannot be for the future.");
            }

            var isValidPayment = Enum.IsDefined(typeof(PaymentType), request.PaymentType);

            if (!isValidPayment)
            {
                throw new ArgumentException("The payment type is not valid.");
            }
        }
    }
}
