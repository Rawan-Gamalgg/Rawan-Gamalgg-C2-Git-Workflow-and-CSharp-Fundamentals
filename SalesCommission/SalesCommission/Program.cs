// ========== EMPLOYEE DATA ==========
using System.Runtime.Intrinsics.X86;

string employeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedSales = 6000m;
decimal monthlyTarget = 120000m;

// ========== VALIDATION ==========
bool isValid = true;
string errorMessage = "";

if(basicSalary < 0)
{
    isValid = false;
    errorMessage += "Error: Basic Salary cannot be negative.\n";
}
if(grossSales < 0)
{
    isValid = false;
    errorMessage += "Error: Gross sales cannot be negative.\n";
}
if(returnedSales < 0)
{
    isValid = false;
    errorMessage += "Error: Returned products value cannot be negative.\n";
}
if(returnedSales > grossSales)
{
    isValid = false;
    errorMessage += "Error: Returned products value cannot exceed gross sales.\n";
}
if(monthlyTarget <= 0)
{
    isValid = false;
    errorMessage += "Error: Monthly target must be greater than zero.\n";
}
if (isValid)
{
    // ========== CALCULATIONS ==========
    decimal netSales = grossSales - returnedSales;
    //Achievement %  net sales ÷ monthly target  100. Always
    //use net sales, never gross.
    decimal achievementPercentage = (netSales / monthlyTarget) * 100;

    decimal commissionRate = 0m;
    if (achievementPercentage < 50)
    {
        commissionRate = 0;
    }
    else if(achievementPercentage >= 50 && achievementPercentage < 100)
    {
        commissionRate = 2;
    }
    else if (achievementPercentage >= 100 && achievementPercentage < 150)
    {
        commissionRate = 5;
    }
    else if (achievementPercentage >= 150)
    {
        commissionRate = 8;
    }
    
    decimal originalCommission = netSales * (commissionRate / 100);

    decimal returnedRate = (returnedSales / grossSales) * 100;
    decimal finalCommission = 0m;
    /*If return rate is more than 10%, the commission is reduced
by 50%: deduction = original commission  50%. Final
commission = original − deduction. Exactly 10%  no
deduction.)*/
    if (returnedRate > 10)
    {
        decimal deduction = originalCommission * 0.5m;
        finalCommission = originalCommission - deduction;
    }
    else if(returnedRate == 10)
    {
        finalCommission = originalCommission;
    }
    

    // ========== REPORT ==========
    Console.WriteLine("Sales Report");
    Console.WriteLine("Employee Name : " + employeeName);
    Console.WriteLine("Basic Salary  : " + basicSalary);
    Console.WriteLine("Net Sales     : " + netSales);
    Console.WriteLine("Gross Sales   : " + grossSales);
    Console.WriteLine("Target        : " + monthlyTarget);
    Console.WriteLine("Achievement   : " + achievementPercentage);
  
}
else
{
    Console.WriteLine(errorMessage);
}
