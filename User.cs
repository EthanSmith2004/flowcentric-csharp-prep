using System;

public class User
{
    public string Name { get; set; }
    private string passwordHash = "";

    public User(string name)
    {
        Name = name;
    }

    public void ChangePassword(string newPassword)
    {
        passwordHash = "HASH_" + newPassword;
    }

    public bool CheckPassword(string password)
    {
        return passwordHash == "HASH_" + password;
    }
}
