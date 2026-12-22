using Task4.Constants;

namespace Task4.Services.Helper;

public static class MoveHelperToolDefinitions
{
    public static object[] Create()
    {
        return [CreateDoesMoveBeatToolDefinition(), CreateSingleMoveToolDefinition(HelperConstants.MovesBeatenByToolName, "List moves this move beats"), CreateSingleMoveToolDefinition(HelperConstants.MovesThatBeatToolName, "List moves that beat this move")];
    }
    private static object CreateDoesMoveBeatToolDefinition()
    {
        return new
        {
            type = "function",
            function = new
            {
                name = HelperConstants.DoesMoveBeatToolName,
                description = "Check if first move beats second",
                parameters = new
                {
                    type = "object",
                    properties = new Dictionary<string, object>
                    {
                        [HelperConstants.FirstMoveTitleArgumentName] = new
                        {
                            type = "string"
                        }
       ,
                        [HelperConstants.SecondMoveTitleArgumentName] = new
                        {
                            type = "string"
                        }

                    }
       ,
                    required = new[] {
 HelperConstants.FirstMoveTitleArgumentName, HelperConstants.SecondMoveTitleArgumentName
}

                }
            }
        }
       ;
    }
    private static object CreateSingleMoveToolDefinition(string toolName, string description)
    {
        return new
        {
            type = "function",
            function = new
            {
                name = toolName,
                description,
                parameters = new
                {
                    type = "object",
                    properties = new Dictionary<string, object>
                    {
                        [HelperConstants.MoveTitleArgumentName] = new
                        {
                            type = "string"
                        }

                    }
       ,
                    required = new[] {
 HelperConstants.MoveTitleArgumentName
}

                }

            }

        }
       ;

    }

}