namespace WebApplicationTestSQL;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("DialogueQuestionsLv5")]
public class DialogueQuestionModel
{
    [Key]
    public int QuestionId { get; set; }

    public int ConversationId { get; set; }

    public int StepNumber { get; set; }

    public string QuestionText { get; set; } = "";

    public string CorrectAnswer { get; set; } = "";

    public string WrongAnswer1 { get; set; } = "";

    public string WrongAnswer2 { get; set; } = "";

    public string WrongAnswer3 { get; set; } = "";

    public string WrongAnswer4 { get; set; } = "";

    // Relationship: this question belongs to one conversation
    public ConversationModel? Conversation { get; set; }
}