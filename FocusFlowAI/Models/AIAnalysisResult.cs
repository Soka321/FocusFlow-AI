using System;

namespace FocusFlowAI.Models;

//represents the complete response from our AI
public class AIAnalysisResult
{

public string Summary {get;set;} = string.Empty;

public List<ActionItem> ActionItems {get;set;} = new();



}
