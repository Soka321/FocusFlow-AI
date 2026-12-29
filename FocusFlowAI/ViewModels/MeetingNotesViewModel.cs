using System.ComponentModel.DataAnnotations;
namespace FocusFlowAI.ViewModels;

public class MeetingNotesViewModel
{
    [Required(ErrorMessage = " Please enter your meeting notes")]
    [MinLength(20,ErrorMessage = " Please enter at least 20 characters." )]
    public string Notes {get;set;} = string.Empty;

}

