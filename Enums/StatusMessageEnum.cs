namespace UserManager.Enums
{
    public enum StatusMessageEnum
    {
        UserDeleted,
        UserUnverifiedDeleted,
        UserBlocked,
        UserUnblocked,


        UsersDeleted,
        UsersUnverifiedDeleted,
        UsersBlocked,
        UsersUnblocked,


        SuccessRegister,
        AccountBlocked,
        AccountDeleted,
        SomethingWentWrong,
        EmailAlreadyExist,
        SuccessChangePassword
    }
    public static class StatusMessage
    {
        public static (string message, string color) Get(StatusMessageEnum status) => status switch
        {
            StatusMessageEnum.SuccessRegister =>("You are successfully registered", "success"),
            StatusMessageEnum.UsersBlocked => ("Users blocked", "success"),
            StatusMessageEnum.UsersDeleted => ("Users deleted", "success"),
            StatusMessageEnum.UsersUnverifiedDeleted => ("Unverified users deleted", "success"),
            StatusMessageEnum.UsersUnblocked => ("Users unlblocked" , "success"),
            StatusMessageEnum.UserBlocked => ("User blocked", "success"),
            StatusMessageEnum.UserDeleted => ("User deleted", "success"),
            StatusMessageEnum.UserUnverifiedDeleted => ("Unverified user deleted", "success"),
            StatusMessageEnum.UserUnblocked => ("User unlblocked", "success"),
            StatusMessageEnum.AccountBlocked => ("Your account is blocked!", "danger"),
            StatusMessageEnum.SomethingWentWrong => ("Something is went wrong. Please try again!", "danger"),
            StatusMessageEnum.EmailAlreadyExist => ("This account with this email is already exist!", "danger"),
            StatusMessageEnum.SuccessChangePassword => ("You succefully changed your password", "success"),
            StatusMessageEnum.AccountDeleted => ("Your account is deleted!" , "danger"),
            _ => ("Just something" , "success")
        };
    }
}
