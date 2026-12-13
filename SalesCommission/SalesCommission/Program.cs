// ========== EMPLOYEE DATA ==========

string employeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedSales = 6000m;
decimal monthlyTarget = 120000m;

// ========== VALIDATION ==========
bool isValid = true;
string errorMessage = "";
if (basicSalary < 0)
{
    isValid = false;
    errorMessage = "Error: Basic salary cannot be negative.";
}
else if (grossSales < 0)
{
    isValid = false;
    errorMessage = "Error: Gross sales cannot be negative.";
}
else if (returnedSales < 0)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot be negative.";
}
else if (returnedSales > grossSales)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot exceed gross sales.";
}
else if (monthlyTarget <= 0)
{
    isValid = false;
    errorMessage = "Error: Monthly target must be greater than zero.";
}
if (isValid)
{
    // ========== CALCULATIONS ==========
    decimal netSales = grossSales - returnedSales;

    decimal achievementPercentage = (netSales / monthlyTarget) * 100;

    decimal commissionRate = 0m;
    if (achievementPercentage < 50)
    {
        commissionRate = 0;
    }
    else if (achievementPercentage >= 50 && achievementPercentage < 100)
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


    decimal returnedRate;
    if (grossSales == 0)
    {
        returnedRate = 0;
    }
    else
    {
        returnedRate = (returnedSales / grossSales) * 100;

    }

    decimal deduction = 0m;

    if (returnedRate > 10)
    {
        deduction = originalCommission * 0.5m;
    }
    decimal finalCommission = originalCommission - deduction;

    //rule 6
    decimal performanceBonus = 0m;
    if(achievementPercentage >= 150 && returnedRate <= 5)
    {
        performanceBonus = 3000m;
    }

    decimal finalCompensation = basicSalary + finalCommission + performanceBonus;


    string performanceStatus = "";
    if (achievementPercentage >= 150)
    {
        performanceStatus = "Outstanding";
    }
    else if (achievementPercentage >= 100 && achievementPercentage < 150)
    {
        performanceStatus = "Target Achieved";
    }
    else if (achievementPercentage >= 50 && achievementPercentage < 100)
    {
        performanceStatus = "Below Target";
    }
    else
    {
        performanceStatus = "Needs Improvement";
    }
    // ========== REPORT ==========
    Console.WriteLine("MONTHLY SALES COMPENSATION REPORT");
    Console.WriteLine("Employee Name : " + employeeName);
    Console.WriteLine("Basic Salary  : " + basicSalary);
    Console.WriteLine("Net Sales     : " + netSales);
    Console.WriteLine("Gross Sales   : " + grossSales);
    Console.WriteLine("Target        : " + monthlyTarget);
    Console.WriteLine("Achievement   : " + achievementPercentage);
    Console.WriteLine("Return Rate     : " + returnedRate);
    Console.WriteLine("Commission Rate : " + commissionRate);
    Console.WriteLine("Original Commission : " + originalCommission);
    Console.WriteLine("Deduction       : " + (deduction));
    Console.WriteLine("Final Commission  : " + finalCommission);
    Console.WriteLine("Performance Bonus : " + performanceBonus);
    Console.WriteLine("Final Compensation : " + finalCompensation);
    Console.WriteLine("Performance Status : " + performanceStatus);
}
else
{
    Console.WriteLine(errorMessage);
}
