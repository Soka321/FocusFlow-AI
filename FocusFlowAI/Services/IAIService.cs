using System;
using FocusFlowAI.Models;

namespace FocusFlowAI.Services;
//This interface defines the AI service operation
public interface IAIService
{

Task<AIAnalysisResult> AnalyzeNotesAsync(string notes, CancellationToken cancellationToken = default);

}
