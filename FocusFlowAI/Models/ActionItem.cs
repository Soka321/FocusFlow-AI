using System;

namespace FocusFlowAI.Models;

public class ActionItem
{
    public int Id {get; set;}
    public string Description {get; set;} = string.Empty; //What needs to be done
    public string? Owner {get; set;}  //person responsible
    public string? DueDate {get; set;}  // the due date for this
    public string Priority {get; set;} = "Not Specified"; // what will be prioritized
    public bool IsCompleted {get; set;} //Tracks whether the task is finished
    



}
