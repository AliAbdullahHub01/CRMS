using System;
using System.IO;

class CRMS
{
    // Global Data Arrays
    static string[] Club_Name = new string[100];
    static string[] Club_Logo = new string[100];
    static int[] Track_Position = new int[100];
    static int Total_Clubs = 0;

    static string[] Member_Name = new string[100];
    static string[] Member_Username = new string[100];
    static string[] Member_Password = new string[100];
    static string[] Member_Club = new string[100];
    static string[] Member_Role = new string[100];
    static int Total_Members = 0;

    static string[] Racer_Name = new string[100];
    static string[] Racer_Club = new string[100];
    static string[] Racer_Car = new string[100];
    static int[] Racer_Position = new int[100];
    static int[] Racer_Points = new int[100];
    static int Total_Racers = 0;

    // ─────────────────────────────────────────────
    // HELPER: Safe ReadLine (never returns null)
    // ─────────────────────────────────────────────
    static string SafeReadLine()
    {
        string input = Console.ReadLine();
        if (input == null) return "";
        return input;
    }

    // ─────────────────────────────────────────────
    // HELPER: null-safe helpers (replaces ?? for old C#)
    // ─────────────────────────────────────────────
    static string OrEmpty(string value)
    {
        if (value == null) return "";
        return value;
    }

    static string OrDefault(string value, string defaultVal)
    {
        if (value == null) return defaultVal;
        return value;
    }

    // ─────────────────────────────────────────────
    // MAIN
    // ─────────────────────────────────────────────
    static void Main()
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Load_Clubs_From_File();
        Load_Members_From_File();
        Load_Racers_From_File();
        Login_Menu();
    }

    // ─────────────────────────────────────────────
    // LOGO
    // ─────────────────────────────────────────────
    static void CRMS_LOGO()
    {
        Console.WriteLine("\n\n");
        Console.WriteLine(" ___________________________________________________________________________________________________ ");
        Console.WriteLine("|                                                                                                   |");
        Console.WriteLine("|  @@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@  |");
        Console.WriteLine("|  @@   ______________________________________________________________________________________  @@  |");
        Console.WriteLine("|  @@  |                                                                                     |  @@  |");
        Console.WriteLine("|  @@  |         __________         ______        _____    ____       _______                |  @@  |");
        Console.WriteLine("|  @@  |        / /  _____ \\      /| |  \\ \\      /| |\\ \\  / /| |     / / ___ \\               |  @@  |");
        Console.WriteLine("|  @@  |       | |  /     \\/     | | |   | |    | | | \\ \\/ / | |    | | /   \\/               |  @@  |");
        Console.WriteLine("|  @@  |       | | |             | | |__/ /     | | |  \\ _/| | |     \\ \\_____                |  @@  |");
        Console.WriteLine("|  @@  |       | | |             | | |  \\ \\     | | |      | | |           \\ \\               |  @@  |");
        Console.WriteLine("|  @@  |       | |  \\_____/\\     | | |  || |    | | |      | | |     /\\___/ | |              |  @@  |");
        Console.WriteLine("|  @@  |        \\_\\________/     |/_/   \\|_|    |/_/       |/_/      \\_____/ /               |  @@  |");
        Console.WriteLine("|  @@  |                                                                                     |  @@  |");
        Console.WriteLine("|  @@  |             CAR           RACING         MANAGEMENT           SYSTEM                |  @@  |");
        Console.WriteLine("|  @@  |                                                                                     |  @@  |");
        Console.WriteLine("|  @@  |_____________________________________________________________________________________|  @@  |");
        Console.WriteLine("|  @@                                                                                           @@  |");
        Console.WriteLine("|  @@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@  |");
        Console.WriteLine("|___________________________________________________________________________________________________|");
        Console.WriteLine("\n\n");
    }

    static void Pause()
    {
        Console.ReadKey(true);
    }

    // ─────────────────────────────────────────────
    // LOGIN MENU
    // ─────────────────────────────────────────────
    static void Login_Menu()
    {
        while (true)
        {
            Console.Clear();
            CRMS_LOGO();
            Console.WriteLine("          @@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@");
            Console.WriteLine("        @@@@@@@@@@@@@@        _____________________________________________________    @@@@@@@@@@@@@@@");
            Console.WriteLine("    @@@@@@@@@@@@@@           ||  >>>>>>>>>>  L O G I N  M E N U   <<<<<<<<<<<   ||        @@@@@@@@@@@@@@@@");
            Console.WriteLine("        @@@@@@@@@@@@@@                                                                 @@@@@@@@@@@@@@@");
            Console.WriteLine("          @@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@");
            Console.WriteLine("1. Admin Login");
            Console.WriteLine("2. Club Manager Login");
            Console.WriteLine("3. Member Login");
            Console.WriteLine("4. Exit");
            Console.WriteLine("===========================================================================================================");
            Console.WriteLine("   ________________________________________________________    ");
            Console.Write("  || >>>>>>>>>>>>>>>>  Enter your choice  <<<<<<<<<<<<<  ||     ");

            int choice;
            int.TryParse(SafeReadLine(), out choice);

            if (choice == 1) Admin_Login();
            else if (choice == 2) Manager_Login();
            else if (choice == 3) Member_Login();
            else if (choice == 4) Environment.Exit(0);
            else
            {
                Console.WriteLine("Invalid choice!");
                Pause();
            }
        }
    }

    // ─────────────────────────────────────────────
    // ADMIN LOGIN
    // ─────────────────────────────────────────────
    static void Admin_Login()
    {
        Console.Clear();
        string Admin_User = "Ali_Abdullah";
        string Admin_Pass = "CS_2025";

        CRMS_LOGO();
        Console.WriteLine(" ________________________________________________________________________________________");
        Console.WriteLine("||_______________________________________________________________________________________|");
        Console.WriteLine("||                         @@@@@@@@@@@@@@@@@@@@@@@@@@@                                   ||");
        Console.WriteLine("||            @@@@@@@@@@@@@@@@@@@@@ ADMIN LOGIN @@@@@@@@@@@@@@@@@@@@@@@@@@               ||");
        Console.WriteLine("||_______________________________________________________________________________________|");
        Console.Write("|| ~~~~~~~~~ Enter Username ~~~~~~~ >> ||  : ");
        string user = SafeReadLine();
        Console.Write("|| ~~~~~~ Enter Password ~~~~~~~~ >> || : ");
        string pass = SafeReadLine();

        if (user == Admin_User && pass == Admin_Pass)
        {
            Console.WriteLine("\n>>>>>>>>>>>>>>>>>>>>> Login Successful <<<<<<<<<<<<<<<<<<<<<<<<");
            Pause();
            Main_Menu();
        }
        else
        {
            Console.WriteLine("\n>>>>>>>>>>>>>>>>>>> Invalid Username or Password <<<<<<<<<<<<<<<<<<<<<<<<<");
            Pause();
        }
    }

    // ─────────────────────────────────────────────
    // MANAGER LOGIN
    // ─────────────────────────────────────────────
    static void Manager_Login()
    {
        Console.Clear();
        int index = -1;
        CRMS_LOGO();
        Console.WriteLine("||         @@@@@@@@@@@@@@@@@@@@@ CLUB MANAGER  LOGIN @@@@@@@@@@@@@@@@@@@@@@@@            ||");
        Console.Write("|| ~~~~~~~~~ Enter Username ~~~~~~~ >> ||  : ");
        string user = SafeReadLine();
        Console.Write("|| ~~~~~~ Enter Password ~~~~~~~~ >> || : ");
        string pass = SafeReadLine();

        for (int i = 0; i < Total_Members; i++)
        {
            if (Member_Username[i] == user && Member_Password[i] == pass)
            {
                index = i;
                break;
            }
        }

        if (index == -1)
        {
            Console.WriteLine("\n>>>>>>>>>>>>>>>>>>> Invalid Manager Credentials <<<<<<<<<<<<<<<<<<<<<<<<<");
            Pause();
            return;
        }

        Console.WriteLine("\n>>>>>>>>>>>>>>>>>>>>> Login Successful <<<<<<<<<<<<<<<<<<<<<<<<");
        Pause();
        Manager_Menu(Member_Club[index]);
    }

    // ─────────────────────────────────────────────
    // MEMBER LOGIN
    // ─────────────────────────────────────────────
    static void Member_Login()
    {
        Console.Clear();
        int index = -1;
        CRMS_LOGO();
        Console.WriteLine("||         @@@@@@@@@@@@@@@@@@@@@ CLUB  MEMBER  LOGIN @@@@@@@@@@@@@@@@@@@@@@@@            ||");
        Console.Write("|| ~~~~~~~~~ Enter Username ~~~~~~~ >> ||  : ");
        string user = SafeReadLine();
        Console.Write("|| ~~~~~~ Enter Password ~~~~~~~~ >> || : ");
        string pass = SafeReadLine();

        for (int i = 0; i < Total_Members; i++)
        {
            if (Member_Username[i] == user && Member_Password[i] == pass)
            {
                index = i;
                break;
            }
        }

        if (index == -1)
        {
            Console.WriteLine("\n>>>> Invalid Member Credentials! <<<<");
            Pause();
            return;
        }

        Console.WriteLine("\n>>>> Login Successful! <<<<");
        if (Member_Role[index] == "Manager")
            Manager_Menu(Member_Club[index]);
        else
            Member_Profile(Member_Name[index]);

        Pause();
    }

    static void Member_Profile(string name)
    {
        Console.Clear();
        Console.WriteLine("====== MEMBER PROFILE ======");
        for (int i = 0; i < Total_Racers; i++)
        {
            if (Racer_Name[i] == name)
            {
                Console.WriteLine("Name     : " + Racer_Name[i]);
                Console.WriteLine("Club     : " + Racer_Club[i]);
                Console.WriteLine("Car      : " + Racer_Car[i]);
                Console.WriteLine("Position : " + Racer_Position[i]);
                Console.WriteLine("Points   : " + Racer_Points[i]);
                Pause();
                return;
            }
        }
        Console.WriteLine("No racer profile found.");
        Pause();
    }

    // ─────────────────────────────────────────────
    // MANAGER MENU
    // ─────────────────────────────────────────────
    static void Manager_Menu(string clubName)
    {
        while (true)
        {
            Console.Clear();
            CRMS_LOGO();
            Console.WriteLine("@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@");
            Console.WriteLine("@@   MANAGER MENU " + clubName + "           @@");
            Console.WriteLine("@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@");
            Console.WriteLine("1. View My Club Racers");
            Console.WriteLine("2. View Leaderboard");
            Console.WriteLine("3. Logout");
            Console.Write("Enter choice: ");

            int ch;
            int.TryParse(SafeReadLine(), out ch);

            if (ch == 1) View_Racers_By_Club(clubName);
            else if (ch == 2) View_Leaderboard();
            else if (ch == 3) break;
            else
            {
                Console.WriteLine("Invalid choice!");
                Pause();
            }
        }
    }

    static void View_Racers_By_Club(string clubName)
    {
        Console.Clear();
        int found = 0;
        Console.WriteLine("====== RACERS OF CLUB ============== " + clubName + " ============== ");
        for (int i = 0; i < Total_Racers; i++)
        {
            if (Racer_Club[i] == clubName)
            {
                Console.WriteLine("Name: " + Racer_Name[i] + " || Car: " + Racer_Car[i] + " || Points: " + Racer_Points[i]);
                found = 1;
            }
        }
        if (found == 0)
            Console.WriteLine("No racers found for this club.");
        Pause();
    }

    // ─────────────────────────────────────────────
    // MAIN MENU (Admin)
    // ─────────────────────────────────────────────
    static void Main_Menu()
    {
        while (true)
        {
            Console.Clear();
            CRMS_LOGO();
            Console.WriteLine("1 >>  Club     Management");
            Console.WriteLine("2 >>  Member   Management");
            Console.WriteLine("3 >>  Racer    Management");
            Console.WriteLine("4 >>  View Club Points");
            Console.WriteLine("5 >>  Exit");
            Console.Write("\n>>>>>>>>>>>>>>>>>>>>>>>>>>   Enter your choice  <<<<<<<<<<<<<<<<<<<<<<<<<<<<<  ");

            int choice;
            int.TryParse(SafeReadLine(), out choice);

            if (choice == 1) Club_Menu();
            else if (choice == 2) Member_Menu();
            else if (choice == 3) Racer_Menu();
            else if (choice == 4) View_Club_Points();
            else if (choice == 5) break;
            else
            {
                Console.WriteLine(" Invalid choice...SIR ");
                Pause();
            }
        }
    }

    // ─────────────────────────────────────────────
    // CLUB MANAGEMENT
    // ─────────────────────────────────────────────
    static void Club_Menu()
    {
        while (true)
        {
            Console.Clear();
            CRMS_LOGO();
            Console.WriteLine("||            @@@@@@@@@@@@@@@@@@@@@ CLUB MANAGEMENT  @@@@@@@@@@@@@@@@@@@@@@@@            ||");
            Console.WriteLine("1.   Add Club");
            Console.WriteLine("2.   View Clubs");
            Console.WriteLine("3.   Update Club");
            Console.WriteLine("4.   Delete Club");
            Console.WriteLine("5.   Back to Main Menu");
            Console.Write("<<<<<<<<<<<<<<<<<<<<<< Enter your option >>>>>>>>>>>>>>>>>>>>>>>>>>>      :  ");

            int c;
            int.TryParse(SafeReadLine(), out c);

            if (c == 1) Add_Club();
            else if (c == 2) View_Clubs();
            else if (c == 3) Update_Club();
            else if (c == 4) Delete_Club();
            else if (c == 5) break;
            else
            {
                Console.WriteLine("Invalid input!");
                Pause();
            }
        }
    }

    static void Add_Club()
    {
        if (Total_Clubs >= 100)
        {
            Console.WriteLine("@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@");
            Console.WriteLine("@@         LIMIT  REACHED        @@");
            Console.WriteLine("@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@");
            Pause();
            return;
        }
        Console.Write("~~~~~~~~~~~~ Enter Club Name ~~~~~~~~~~~~ >>  : ");
        Club_Name[Total_Clubs] = SafeReadLine();
        Console.Write("~~~~~~~~~~~~ Enter Club Logo Text ~~~~~~~~~~~~ >>  : ");
        Club_Logo[Total_Clubs] = SafeReadLine();
        Console.Write("~~~~~~~~~~~~ Enter Track Position (1 to 100) ~~~~~~~~~~~~ >>  : ");
        int.TryParse(SafeReadLine(), out Track_Position[Total_Clubs]);

        Console.WriteLine("@@@ CLUB ADDED SUCCESSFULLY @@@");
        Total_Clubs++;
        Pause();
        Save_Clubs_To_File();
    }

    static void View_Clubs()
    {
        if (Total_Clubs == 0)
        {
            Console.WriteLine("@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@");
            Console.WriteLine("@@     No Club Record Found       @@");
            Console.WriteLine("@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@");
            Pause();
            return;
        }
        for (int i = 0; i < Total_Clubs; i++)
        {
            Console.WriteLine("\n|----------------------------------------------| ");
            Console.WriteLine("Club No        : " + (i + 1));
            Console.WriteLine("Club Name      : " + Club_Name[i]);
            Console.WriteLine("Club Logo      : " + Club_Logo[i]);
            Console.WriteLine("Track Position : " + Track_Position[i]);
        }
        Pause();
    }

    static void Update_Club()
    {
        if (Total_Clubs == 0)
        {
            Console.WriteLine("No Club Record Found!");
            Pause();
            return;
        }
        Console.Write("\n~~~~~~~~~~~ Enter Club Number to Update ~~~~~~~~~~~~~>>>>>  : ");
        int Club_No;
        int.TryParse(SafeReadLine(), out Club_No);
        if (Club_No < 1 || Club_No > Total_Clubs)
        {
            Console.WriteLine("@@@ Invalid Club Number! @@@");
            Pause();
            return;
        }
        Console.Write("~~~~~~~~~~~~~ Enter New Club Name ~~~~~~~~~~~~~ >>> : ");
        Club_Name[Club_No - 1] = SafeReadLine();
        Console.Write("~~~~~~~~~~~~~ Enter New Club Logo Text ~~~~~~~~~~~~~ >>> : ");
        Club_Logo[Club_No - 1] = SafeReadLine();
        Console.Write("~~~~~~~~~~~~~ Enter New Track Position (1 to 100) ~~~~~~~~~~~~~ >>> : ");
        int.TryParse(SafeReadLine(), out Track_Position[Club_No - 1]);

        Console.WriteLine("@@|| >>>>>>>>>>>>>>>> CLUB UPDATED SUCCESSFULLY  <<<<<<<<<<<<<<<< ||@@");
        Pause();
        Save_Clubs_To_File();
    }

    static void Delete_Club()
    {
        if (Total_Clubs == 0)
        {
            Console.WriteLine("@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@");
            Console.WriteLine("@@     No Club Data to Delete     @@");
            Console.WriteLine("@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@");
            Pause();
            return;
        }
        Console.Write("\n~~~~~~~~ Enter Club Number to Delete ~~~~~~~~ >> ");
        int club_no;
        int.TryParse(SafeReadLine(), out club_no);
        if (club_no < 1 || club_no > Total_Clubs)
        {
            Console.WriteLine("@@@ Invalid Club Number! @@@");
            Pause();
            return;
        }
        int index = club_no - 1;
        for (int i = index; i < Total_Clubs - 1; i++)
        {
            Club_Name[i] = Club_Name[i + 1];
            Club_Logo[i] = Club_Logo[i + 1];
            Track_Position[i] = Track_Position[i + 1];
        }
        Total_Clubs--;
        Console.WriteLine("\n>>>>>>>>>>>> Club Deleted Successfully! <<<<<<<<<<<<");
        Pause();
        Save_Clubs_To_File();
    }

    // ─────────────────────────────────────────────
    // MEMBER MANAGEMENT
    // ─────────────────────────────────────────────
    static void Member_Menu()
    {
        while (true)
        {
            Console.Clear();
            CRMS_LOGO();
            Console.WriteLine("||  >>>>>>>>>>  MEMBERS MANAGEMENT   <<<<<<<<<<<   ||");
            Console.WriteLine("1 >> Add Member");
            Console.WriteLine("2 >> View Members");
            Console.WriteLine("3 >> Update Member");
            Console.WriteLine("4 >> Delete Member");
            Console.WriteLine("5 >> Back");
            Console.Write("Enter your option    :  ");

            int m;
            int.TryParse(SafeReadLine(), out m);

            if (m == 1) Add_Member();
            else if (m == 2) View_Members();
            else if (m == 3) Update_Member();
            else if (m == 4) Delete_Member();
            else if (m == 5) break;
            else
            {
                Console.WriteLine("Invalid Option!");
                Pause();
            }
        }
    }

    static void Add_Member()
    {
        if (Total_Members >= 100)
        {
            Console.WriteLine("@@@ LIMIT REACHED @@@");
            Pause();
            return;
        }
        Console.Write("~~~~~~~~~~~~ Enter Member Name ~~~~~~~~~~~~ >>  : ");
        Member_Name[Total_Members] = SafeReadLine();
        Console.Write("~~~~~~~~~~~~ Enter Member Username ~~~~~~~~~~~~ >>  : ");
        Member_Username[Total_Members] = SafeReadLine();
        Console.Write("~~~~~~~~~~~~ Enter Member Password ~~~~~~~~~~~~ >>  : ");
        Member_Password[Total_Members] = SafeReadLine();
        Console.Write("~~~~~~~~~~~~ Enter Member Club Name ~~~~~~~~~~~~ >>  : ");
        Member_Club[Total_Members] = SafeReadLine();
        Console.Write("~~~~~~~~~~~~ Enter Role (Member/Manager) ~~~~~~~~~~~~ >>  : ");
        Member_Role[Total_Members] = SafeReadLine();

        Console.WriteLine("@@@ MEMBER  ADDED  SUCCESSFUL @@@");
        Total_Members++;
        Pause();
        Save_Members_To_File();
    }

    static void View_Members()
    {
        if (Total_Members == 0)
        {
            Console.WriteLine("@@     No Member Record Found     @@");
            Pause();
            return;
        }
        for (int i = 0; i < Total_Members; i++)
        {
            Console.WriteLine("\n|----------------------------------------------| ");
            Console.WriteLine("Member No       : " + (i + 1));
            Console.WriteLine("Member Name     : " + Member_Name[i]);
            Console.WriteLine("Member Username : " + Member_Username[i]);
            Console.WriteLine("Member Password : " + Member_Password[i]);
            Console.WriteLine("Member Club     : " + Member_Club[i]);
            Console.WriteLine("Member Role     : " + Member_Role[i]);
        }
        Pause();
    }

    static void Update_Member()
    {
        if (Total_Members == 0)
        {
            Console.WriteLine("@@    No Member Record Found   @@");
            Pause();
            return;
        }
        Console.Write("\n~~~~~~~~~~~ Enter Member Number to Update ~~~~~~~~~~~~~>>>>>  : ");
        int Member_No;
        int.TryParse(SafeReadLine(), out Member_No);
        if (Member_No < 1 || Member_No > Total_Members)
        {
            Console.WriteLine("@@      Member Not Found!      @@");
            Pause();
            return;
        }
        Console.Write("~~~~~~~~~~~~~ Enter New Member Name ~~~~~~~~~~~~~ >>> : ");
        Member_Name[Member_No - 1] = SafeReadLine();
        Console.Write("~~~~~~~~~~~~~ Enter New Member Username ~~~~~~~~~~~~~ >>> : ");
        Member_Username[Member_No - 1] = SafeReadLine();
        Console.Write("~~~~~~~~~~~~~ Enter New Member Password ~~~~~~~~~~~~~ >>> : ");
        Member_Password[Member_No - 1] = SafeReadLine();
        Console.Write("~~~~~~~~~~~~~ Enter New Member Club Name ~~~~~~~~~~~~~ >>> : ");
        Member_Club[Member_No - 1] = SafeReadLine();
        Console.Write("~~~~~~~~~~~~~ Enter New Member Role (Member/Manager) ~~~~~~~~~~~~~ >>> : ");
        Member_Role[Member_No - 1] = SafeReadLine();

        Console.WriteLine("@@|| >>>>>>>>>>>>>> MEMBER UPDATED SUCCESSFULLY <<<<<<<<<<<<<<   ||@@");
        Pause();
        Save_Members_To_File();
    }

    static void Delete_Member()
    {
        if (Total_Members == 0)
        {
            Console.WriteLine("@@   No Member Data to Delete  @@");
            Pause();
            return;
        }
        Console.Write("\n~~~~~~~~ Enter Member Number to Delete ~~~~~~~~ >> ");
        int member_no;
        int.TryParse(SafeReadLine(), out member_no);
        if (member_no < 1 || member_no > Total_Members)
        {
            Console.WriteLine("@@@ Invalid Member Number! @@@");
            Pause();
            return;
        }
        int index = member_no - 1;
        for (int i = index; i < Total_Members - 1; i++)
        {
            Member_Name[i] = Member_Name[i + 1];
            Member_Username[i] = Member_Username[i + 1];
            Member_Password[i] = Member_Password[i + 1];
            Member_Club[i] = Member_Club[i + 1];
            Member_Role[i] = Member_Role[i + 1];
        }
        Total_Members--;
        Console.WriteLine("\n>>>>>>>>>>>> Member Deleted Successfully! <<<<<<<<<<<<");
        Pause();
        Save_Members_To_File();
    }

    // ─────────────────────────────────────────────
    // RACER MANAGEMENT
    // ─────────────────────────────────────────────
    static void Racer_Menu()
    {
        while (true)
        {
            Console.Clear();
            CRMS_LOGO();
            Console.WriteLine("||            @@@@@@@@@@@@@@@@@@@@@ RACERS MANAGEMENT @@@@@@@@@@@@@@@@@@@@@@             ||");
            Console.WriteLine("1 >>   Add Racer");
            Console.WriteLine("2 >>   View Racers");
            Console.WriteLine("3 >>   Update Racer");
            Console.WriteLine("4 >>   Delete Racer");
            Console.WriteLine("5 >>   Enter Race Results");
            Console.WriteLine("6 >>   View Leaderboard");
            Console.WriteLine("7 >>   Search Racer");
            Console.WriteLine("8 >>   Back to Main Menu");
            Console.Write("<<<<<<<<<<<<<<<<<<<<<< Enter your option >>>>>>>>>>>>>>>>>>>>>>>>>>>      :  ");

            int r;
            int.TryParse(SafeReadLine(), out r);

            if (r == 1) Add_Racer();
            else if (r == 2) View_Racers();
            else if (r == 3) Update_Racer();
            else if (r == 4) Delete_Racer();
            else if (r == 5) Enter_Race_Results();
            else if (r == 6) View_Leaderboard();
            else if (r == 7) Search_Racer();
            else if (r == 8) break;
            else
            {
                Console.WriteLine("Invalid input!");
                Pause();
            }
        }
    }

    static void Add_Racer()
    {
        if (Total_Racers >= 100)
        {
            Console.WriteLine("@@@ LIMIT REACHED @@@");
            Pause();
            return;
        }
        Console.Write("~~~~~~~~~~~~ Enter Racer Name ~~~~~~~~~~~~ >>  : ");
        Racer_Name[Total_Racers] = SafeReadLine();
        Console.Write("~~~~~~~~~~~~ Enter Racer Club ~~~~~~~~~~~~ >>  : ");
        Racer_Club[Total_Racers] = SafeReadLine();
        Console.Write("~~~~~~~~~~~~ Enter Racer Car ~~~~~~~~~~~~ >>  : ");
        Racer_Car[Total_Racers] = SafeReadLine();
        Console.Write("~~~~~~~~~~~~ Enter Racer Position (1 to 100) ~~~~~~~~~~~~ >>  : ");
        int.TryParse(SafeReadLine(), out Racer_Position[Total_Racers]);
        Console.Write("~~~~~~~~~~~~ Enter Racer Points ~~~~~~~~~~~~ >>  : ");
        int.TryParse(SafeReadLine(), out Racer_Points[Total_Racers]);

        Console.WriteLine("@@@ RACER  ADDED  SUCCESSFUL @@@");
        Total_Racers++;
        Pause();
        Save_Racers_To_File();
    }

    static void View_Racers()
    {
        if (Total_Racers == 0)
        {
            Console.WriteLine("@@     No Racer Record Found      @@");
            Pause();
            return;
        }
        for (int i = 0; i < Total_Racers; i++)
        {
            Console.WriteLine("\n|---------------------------------------------| ");
            Console.WriteLine("Racer No       : " + (i + 1));
            Console.WriteLine("Racer Name     : " + Racer_Name[i]);
            Console.WriteLine("Racer Club     : " + Racer_Club[i]);
            Console.WriteLine("Racer Car      : " + Racer_Car[i]);
            Console.WriteLine("Racer Position : " + Racer_Position[i]);
            Console.WriteLine("Racer Points   : " + Racer_Points[i]);
        }
        Pause();
    }

    static void Update_Racer()
    {
        if (Total_Racers == 0)
        {
            Console.WriteLine("@@    No Racer Record Found    @@");
            Pause();
            return;
        }
        Console.Write("\n~~~~~~~~~~~ Enter Racer Number to Update ~~~~~~~~~~~~~>>>>>  : ");
        int Racer_No;
        int.TryParse(SafeReadLine(), out Racer_No);
        if (Racer_No < 1 || Racer_No > Total_Racers)
        {
            Console.WriteLine("@@      Racer Not Found!       @@");
            Pause();
            return;
        }
        Console.Write("~~~~~~~~~~~~~ Enter New Racer Name ~~~~~~~~~~~~~ >>> : ");
        Racer_Name[Racer_No - 1] = SafeReadLine();
        Console.Write("~~~~~~~~~~~~~ Enter New Racer Club ~~~~~~~~~~~~~ >>> : ");
        Racer_Club[Racer_No - 1] = SafeReadLine();
        Console.Write("~~~~~~~~~~~~~ Enter New Racer Car ~~~~~~~~~~~~~ >>> : ");
        Racer_Car[Racer_No - 1] = SafeReadLine();
        Console.Write("~~~~~~~~~~~~~ Enter New Racer Position (1 to 100) ~~~~~~~~~~~~~ >>> : ");
        int.TryParse(SafeReadLine(), out Racer_Position[Racer_No - 1]);
        Console.Write("~~~~~~~~~~~~~ Enter New Racer Points ~~~~~~~~~~~~~ >>> : ");
        int.TryParse(SafeReadLine(), out Racer_Points[Racer_No - 1]);

        Console.WriteLine("@@|| >>>>>>>>>>>>>>>> RACER UPDATED SUCCESSFULLY  <<<<<<<<<<<<<<<< ||@@");
        Pause();
        Save_Racers_To_File();
    }

    static void Delete_Racer()
    {
        if (Total_Racers == 0)
        {
            Console.WriteLine("@@   No Racer Data to Delete   @@");
            Pause();
            return;
        }
        Console.Write("\n~~~~~~~~ Enter Racer Number to Delete ~~~~~~~~ >> ");
        int racer_no;
        int.TryParse(SafeReadLine(), out racer_no);
        if (racer_no < 1 || racer_no > Total_Racers)
        {
            Console.WriteLine("@@@ Invalid Racer Number! @@@");
            Pause();
            return;
        }
        int index = racer_no - 1;
        for (int i = index; i < Total_Racers - 1; i++)
        {
            Racer_Name[i] = Racer_Name[i + 1];
            Racer_Club[i] = Racer_Club[i + 1];
            Racer_Car[i] = Racer_Car[i + 1];
            Racer_Position[i] = Racer_Position[i + 1];
            Racer_Points[i] = Racer_Points[i + 1];
        }
        Total_Racers--;
        Console.WriteLine("@@@  Racer deleted successfully @@@");
        Pause();
        Save_Racers_To_File();
    }

    static void Enter_Race_Results()
    {
        if (Total_Racers == 0)
        {
            Console.WriteLine("@@    No Racers Found!     @@");
            Pause();
            return;
        }
        Console.Write("\n~~~~~~~~ Enter Racer Name ~~~~~~~~ >>> : ");
        string search_name = SafeReadLine();
        int index = -1;

        for (int i = 0; i < Total_Racers; i++)
        {
            if (Racer_Name[i] == search_name)
            {
                index = i;
                break;
            }
        }

        if (index == -1)
        {
            Console.WriteLine("@@     Racer Not Found     @@");
            Pause();
            return;
        }

        int position = 0;
        Console.Write("~~~~ Enter Final Position (1 - " + Total_Racers + ") ~~~~ >>> : ");
        int.TryParse(SafeReadLine(), out position);
        while (position < 1 || position > Total_Racers)
        {
            Console.Write("Invalid Position! Re-enter: ");
            int.TryParse(SafeReadLine(), out position);
        }

        Racer_Position[index] = position;
        if (position == 1) Racer_Points[index] += 25;
        else if (position == 2) Racer_Points[index] += 18;
        else if (position == 3) Racer_Points[index] += 15;
        else Racer_Points[index] += 5;

        Console.WriteLine("\n>>>>>>>>>> Race Result Saved Successfully! <<<<<<<<<<");
        Pause();
        Save_Racers_To_File();
    }

    static void View_Leaderboard()
    {
        if (Total_Racers == 0)
        {
            Console.WriteLine("@@     No Racers Found!    @@");
            Pause();
            return;
        }

        string[] Temp_Name = new string[Total_Racers];
        string[] Temp_Club = new string[Total_Racers];
        int[] Temp_Points = new int[Total_Racers];

        for (int i = 0; i < Total_Racers; i++)
        {
            Temp_Name[i] = Racer_Name[i];
            Temp_Club[i] = Racer_Club[i];
            Temp_Points[i] = Racer_Points[i];
        }

        // Bubble sort descending by points
        for (int i = 0; i < Total_Racers - 1; i++)
        {
            for (int j = i + 1; j < Total_Racers; j++)
            {
                if (Temp_Points[j] > Temp_Points[i])
                {
                    int tp = Temp_Points[i]; Temp_Points[i] = Temp_Points[j]; Temp_Points[j] = tp;
                    string tn = Temp_Name[i]; Temp_Name[i] = Temp_Name[j]; Temp_Name[j] = tn;
                    string tc = Temp_Club[i]; Temp_Club[i] = Temp_Club[j]; Temp_Club[j] = tc;
                }
            }
        }

        Console.Clear();
        Console.WriteLine("@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@");
        Console.WriteLine("@@||    >>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>   Leader Board   <<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<    ||@@");
        Console.WriteLine("@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@");
        Console.WriteLine("");
        Console.WriteLine("  |  Rank  |  Racer Name          |  Club                |  Points  |");
        Console.WriteLine("  |--------|----------------------|----------------------|----------|");

        for (int i = 0; i < Total_Racers; i++)
        {
            // String.Format used instead of $ interpolation for old .NET compatibility
            Console.WriteLine(String.Format("  |  {0,-5} |  {1,-20}|  {2,-20}|  {3,-8}|",
                i + 1, Temp_Name[i], Temp_Club[i], Temp_Points[i]));
        }

        Console.WriteLine("=======================================================================");
        Pause();
    }

    static void Search_Racer()
    {
        if (Total_Racers == 0)
        {
            Console.WriteLine("@@     No Racers Found!     @@");
            Pause();
            return;
        }

        Console.Write("\n~~~~~~~~ Enter Racer Name to Search ~~~~~~~~ >>> : ");
        string Search_Name = SafeReadLine();
        int found = 0;

        for (int i = 0; i < Total_Racers; i++)
        {
            if (Racer_Name[i] == Search_Name)
            {
                Console.WriteLine("\n>>>>>>>>>>>> Racer Details <<<<<<<<<<<<");
                Console.WriteLine("Racer Name     : " + Racer_Name[i]);
                Console.WriteLine("Club Name      : " + Racer_Club[i]);
                Console.WriteLine("Car Type       : " + Racer_Car[i]);
                Console.WriteLine("Track Position : " + Racer_Position[i]);
                Console.WriteLine("Points         : " + Racer_Points[i]);
                found = 1;
                break;
            }
        }

        if (found == 0)
            Console.WriteLine("@@    Racer Not Found!     @@");

        Pause();
    }

    static void View_Club_Points()
    {
        if (Total_Racers == 0)
        {
            Console.WriteLine("@@  No Racers Found!       @@");
            Pause();
            return;
        }

        string[] Club_Names = new string[100];
        int[] Club_Points = new int[100];
        int count = 0;

        for (int i = 0; i < Total_Racers; i++)
        {
            int found = -1;
            for (int j = 0; j < count; j++)
            {
                if (Club_Names[j] == Racer_Club[i])
                {
                    found = j;
                    break;
                }
            }
            if (found == -1)
            {
                Club_Names[count] = Racer_Club[i];
                Club_Points[count] = Racer_Points[i];
                count++;
            }
            else
            {
                Club_Points[found] += Racer_Points[i];
            }
        }

        Console.Clear();
        Console.WriteLine("|============= CLUB WISE POINTS =============|");
        Console.WriteLine("|      Club Name           Total Points      |");
        Console.WriteLine("|--------------------------------------------|");
        for (int i = 0; i < count; i++)
            Console.WriteLine(Club_Names[i] + "\t\t" + Club_Points[i]);

        Console.WriteLine("================================================");
        Pause();
    }

    // ─────────────────────────────────────────────
    // FILE I/O  (compatible with old .NET)
    // ─────────────────────────────────────────────
    static void Save_Racers_To_File()
    {
        try
        {
            using (StreamWriter file = new StreamWriter("Racers.txt"))
            {
                for (int i = 0; i < Total_Racers; i++)
                {
                    file.WriteLine(Racer_Name[i]);
                    file.WriteLine(Racer_Club[i]);
                    file.WriteLine(Racer_Car[i]);
                    file.WriteLine(Racer_Position[i]);
                    file.WriteLine(Racer_Points[i]);
                }
            }
        }
        catch (Exception ex) { Console.WriteLine("Error saving Racers file: " + ex.Message); }
    }

    static void Load_Racers_From_File()
    {
        if (!File.Exists("Racers.txt")) { Console.WriteLine("Racers file not found"); return; }
        Total_Racers = 0;
        try
        {
            using (StreamReader file = new StreamReader("Racers.txt"))
            {
                while (!file.EndOfStream && Total_Racers < 100)
                {
                    string name = file.ReadLine();
                    if (name == null || name == "") break;
                    Racer_Name[Total_Racers] = name;
                    Racer_Club[Total_Racers] = OrEmpty(file.ReadLine());
                    Racer_Car[Total_Racers] = OrEmpty(file.ReadLine());
                    int.TryParse(OrDefault(file.ReadLine(), "0"), out Racer_Position[Total_Racers]);
                    int.TryParse(OrDefault(file.ReadLine(), "0"), out Racer_Points[Total_Racers]);
                    Total_Racers++;
                }
            }
        }
        catch (Exception ex) { Console.WriteLine("Error loading Racers file: " + ex.Message); }
    }

    static void Save_Clubs_To_File()
    {
        try
        {
            using (StreamWriter file = new StreamWriter("Clubs.txt"))
            {
                for (int i = 0; i < Total_Clubs; i++)
                {
                    file.WriteLine(Club_Name[i]);
                    file.WriteLine(Club_Logo[i]);
                    file.WriteLine(Track_Position[i]);
                }
            }
        }
        catch (Exception ex) { Console.WriteLine("Error saving Clubs file: " + ex.Message); }
    }

    static void Load_Clubs_From_File()
    {
        if (!File.Exists("Clubs.txt")) return;
        Total_Clubs = 0;
        try
        {
            using (StreamReader file = new StreamReader("Clubs.txt"))
            {
                while (!file.EndOfStream && Total_Clubs < 100)
                {
                    string name = file.ReadLine();
                    if (name == null || name == "") break;
                    Club_Name[Total_Clubs] = name;
                    Club_Logo[Total_Clubs] = OrEmpty(file.ReadLine());
                    int.TryParse(OrDefault(file.ReadLine(), "0"), out Track_Position[Total_Clubs]);
                    Total_Clubs++;
                }
            }
        }
        catch (Exception ex) { Console.WriteLine("Error loading Clubs file: " + ex.Message); }
    }

    static void Save_Members_To_File()
    {
        try
        {
            using (StreamWriter file = new StreamWriter("Members.txt"))
            {
                for (int i = 0; i < Total_Members; i++)
                {
                    file.WriteLine(Member_Name[i]);
                    file.WriteLine(Member_Username[i]);
                    file.WriteLine(Member_Password[i]);
                    file.WriteLine(Member_Club[i]);
                    file.WriteLine(Member_Role[i]);
                }
            }
        }
        catch (Exception ex) { Console.WriteLine("Error saving Members file: " + ex.Message); }
    }

    static void Load_Members_From_File()
    {
        if (!File.Exists("Members.txt")) return;
        Total_Members = 0;
        try
        {
            using (StreamReader file = new StreamReader("Members.txt"))
            {
                while (!file.EndOfStream && Total_Members < 100)
                {
                    string name = file.ReadLine();
                    if (name == null || name == "") break;
                    Member_Name[Total_Members] = name;
                    Member_Username[Total_Members] = OrEmpty(file.ReadLine());
                    Member_Password[Total_Members] = OrEmpty(file.ReadLine());
                    Member_Club[Total_Members] = OrEmpty(file.ReadLine());
                    Member_Role[Total_Members] = OrDefault(file.ReadLine(), "Member");
                    Total_Members++;
                }
            }
        }
        catch (Exception ex) { Console.WriteLine("Error loading Members file: " + ex.Message); }
    }
}
