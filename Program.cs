//Check database for below
bool isKycVerified = true;
bool isAccountActive = true;
string uniqueId = "12345";
decimal creditLimit = 5000.00m;
decimal outstandingBalance = 4800.00m;
decimal singleTransactionLimit = 1000.00m;
decimal availableBalance = creditLimit - outstandingBalance;

//Collect customer info and decimal parse payment amount for calculation
Console.Write("Please enter your first name :");
string firstName = Console.ReadLine() ?? "";
Console.Write("Please enter your last name :");
string lastName = Console.ReadLine() ?? "";
Console.Write("Please enter your Unique ID :");
string uniqueIdInput = Console.ReadLine() ?? "";

//Whoop Whoop! thats the sound of the police.

if (uniqueId == uniqueIdInput)
  {

   Console.WriteLine($"Welcome {firstName} {lastName}.");
   Console.Write("Please enter your payment amount :");
   string paymentAmountInput = Console.ReadLine() ?? "";
   decimal paymentAmount = decimal.Parse(paymentAmountInput);

   Console.WriteLine("CUSTOMER ACCOUNT SUMMARY");
   Console.WriteLine($"Credit limit: £{creditLimit:F2}");
   Console.WriteLine($"Outstanding Balance: £{outstandingBalance:F2}");
   Console.WriteLine($"Available Balance: £{availableBalance:F2}");

//Condition to process payments
//I used variable instead of hard coding tran. limit in condition incase business rules change
//Also I belive customers set this themselves so its gonna be a readline somewhere else in the code 

   if (paymentAmount <= 0)
    {
     Console.WriteLine("Status: Declined");
     Console.WriteLine("invalid amount entered please enter positive amount");
    }
   else if(!isKycVerified)
    {
     Console.WriteLine("Status: Declined");
     Console.WriteLine("Please give us a call, your account is currently under a review");
    }
  else if(!isAccountActive)
    {
     Console.WriteLine("Status: Declined");
     Console.WriteLine("Your account is currently on hold, please give us a call");
    }
  else if (paymentAmount > singleTransactionLimit)
    {
     Console.WriteLine("Status: Declined");
     Console.WriteLine("Single transaction limit exceeded, change in card settings if MAH" );
    }
  else if (paymentAmount > availableBalance)
    {
     Console.WriteLine("Status: Declined");
     Console.WriteLine($"Entered amount is above your available balance: £{availableBalance:F2}");
    }
  else{
     Console.WriteLine("TRANSACTION RESULT");
     Console.WriteLine($"Payment amount: £{paymentAmount:F2}");
     Console.WriteLine($"Previous outstanding balance: £{outstandingBalance:F2}");
     Console.WriteLine($"Previous available credit: £{availableBalance:F2}");
     outstandingBalance += paymentAmount;
     availableBalance = creditLimit - outstandingBalance;
     Console.WriteLine("Status: Approved");
     Console.WriteLine("UPDATED ACCOUNT SUMMARY");
     Console.WriteLine($"Outstanding Balance: £{outstandingBalance:F2}");
     Console.WriteLine($"Available credit: £{availableBalance:F2}");
    }
 }
else{ 
  Console.WriteLine ("Invalid Unique ID session over :(");
}