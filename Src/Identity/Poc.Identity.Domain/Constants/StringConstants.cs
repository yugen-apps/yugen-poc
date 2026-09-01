namespace Poc.Identity.Domain.Constants;

public static class StringConstants
{
    public const string Cancel = "Cancel";
    public const string Save = "Save";
    public const string Yes = "YES";
    public const string No = "NO";

    public static class SaveDialog
    {
        public const string Fail = "Saved Failed";
        public const string Success = "Saved Successfully";
    }

    public static class DeleteDialog
    {
        public const string Fail = "Delete Failed";
        public const string Message = "Are you sure you want to delete the selected item? Deleting can not be undone!";
        public const string Success = "Delete Successfully";
        public const string Title = "Delete Confirmation";
    }
}