// See https://aka.ms/new-console-template for more information


// ========== EMPLOYEE DATA ==========
string employeeName = "Mahmoud Elsisi";
decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedProducts = 6000m;
decimal monthlyTarget = 120000m;

// ========== VALIDATION ==========
bool isValid = true;
string errorMessage = "";

if (isValid)
{
    // ========== CALCULATIONS ==========
    decimal netSales = grossSales - returnedProducts;
    decimal targetAchievement = netSales / monthlyTarget * 100;

    // ========== REPORT ==========
    Console.WriteLine($"Employee Name : {employeeName}");
    Console.WriteLine($"Net Sales     : {netSales:N2} EGP");
    Console.WriteLine($"Target Achievement : {targetAchievement:N2}%");
}
else
{
    Console.WriteLine(errorMessage);
}