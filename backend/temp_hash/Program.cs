using BCrypt.Net;

// Generate proper hash for Admin@123
string password = "Admin@123";
string hash = BCrypt.Net.BCrypt.HashPassword(password, 11);
Console.WriteLine($"Password: {password}");
Console.WriteLine($"Hash: {hash}");
Console.WriteLine();
Console.WriteLine("Verify: " + BCrypt.Net.BCrypt.Verify(password, hash));
