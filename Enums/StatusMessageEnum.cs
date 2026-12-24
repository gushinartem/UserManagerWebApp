namespace UserManager.Enums
{
    public enum StatusMessageEnum
    {
        SuccessRegister,
        UsersDeletion,
        UsersBlocked,
        UsersUnblocked,
        AccountBlocked,
        SomethingWentWrong,
        EmailAlreadyExist
    }
    public static class StatusMessage
    {
        public static (string message, string color) Get(StatusMessageEnum status) => status switch
        {
            StatusMessageEnum.SuccessRegister =>("You are successfully registered", "success"),
            StatusMessageEnum.UsersBlocked => ("Users blocked", "success"),
            StatusMessageEnum.UsersDeletion => ("Users deleted", "success"),
            StatusMessageEnum.UsersUnblocked => ("Users unlblocked" , "success"),
            StatusMessageEnum.AccountBlocked => ("Your account is blocked!", "danger"),
            StatusMessageEnum.SomethingWentWrong => ("Something is went wrong. Please try again!", "danger"),
            StatusMessageEnum.EmailAlreadyExist => ("This account with this email is already exist!", "danger"),
            _ => ("Just something" , "success")
        };
    }
}
