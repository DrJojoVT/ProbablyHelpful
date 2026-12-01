using System;

namespace ProbablyHelpful
{
    public sealed class DialogueBuilder
    {
        private readonly Dialogue _root;
        private readonly string _defaultTitle;
        private Dialogue _current;
        private bool _hasAnyLine;

        public Dialogue Root => _root;

        public DialogueBuilder(Dialogue root, string defaultTitle)
        {
            _root = root ?? throw new ArgumentNullException(nameof(root));
            _defaultTitle = defaultTitle ?? "";
            _current = _root;
        }
        public DialogueBuilder Line(string text, Action startAction = null, Action endAction = null, float? endActionDelay = null, int? priority = null)
        {
            return Line(_defaultTitle, text, startAction, endAction, endActionDelay, priority);
        }

        public DialogueBuilder Line(string title, string text, Action startAction = null, Action endAction = null, float? endActionDelay = null, int? priority = null)
        {
            Dialogue line = GetOrCreateNextLine();
            line.SetText(title, text);
            if (startAction != null)
            {
                line.SetStartAction(startAction);
            }
            if (endAction != null)
            {
                line.SetEndAction(endAction);
            }
            if (endActionDelay.HasValue)
            {
                line.endActionDelay = endActionDelay.Value;
            }
            if (priority.HasValue)
            {
                line.priority = priority.Value;
            }
            return this;
        }

        public DialogueBuilder LocalizedDialogue(string dialogueKey, Action startAction = null, Action endAction = null, float? endActionDelay = null, int? priority = null)
        {
            return Line(LocHelper.GetLocalizedDialogue(dialogueKey), startAction, endAction, endActionDelay, priority);
        }

        public DialogueBuilder StartAction(Action startAction)
        {
            _current.SetStartAction(startAction);
            return this;
        }

        public DialogueBuilder EndAction(Action endAction)
        {
            _current.SetEndAction(endAction);
            return this;
        }
        public DialogueBuilder Leave() => EndAction(() => DialogUIManager.Instance.CurrentClientLeave());

        public DialogueBuilder EndActionDelay(float seconds)
        {
            _current.endActionDelay = seconds;
            return this;
        }

        public DialogueBuilder Priority(int priority)
        {
            _current.priority = priority;
            return this;
        }

        public DialogueBuilder Choice(
            GameItem choiceItem,
            string name,
            string description,
            Action<DialogueBuilder> buildBranch,
            Action choiceAction = null,
            Func<bool> choiceEnabled = null)
        {
            if (buildBranch == null)
            {
                throw new ArgumentNullException(nameof(buildBranch));
            }

            Dialogue branch = new Dialogue
            {
                priority = _current.priority
            };
            buildBranch(new DialogueBuilder(branch, _defaultTitle));
            _current.AddChoice(choiceItem, name, description, branch, choiceAction, choiceEnabled);
            return this;
        }

        public DialogueBuilder Choice(
            GameItem choiceItem,
            string name,
            Action<DialogueBuilder> buildBranch,
            Action choiceAction = null,
            Func<bool> choiceEnabled = null)
        {
            return Choice(choiceItem, name, "", buildBranch, choiceAction, choiceEnabled);
        }

        public DialogueBuilder Choice(
            string name,
            Action<DialogueBuilder> buildBranch,
            Action choiceAction = null,
            Func<bool> choiceEnabled = null)
        {
            return Choice(DirectoryMaster.Item("$"), name, "", buildBranch, choiceAction, choiceEnabled);
        }

        

        public DialogueBuilder ChoiceTargetable(
            GameItem choiceItem,
            string name,
            string description,
            Action<DialogueBuilder> buildBranch,
            Action choiceAction = null)
        {
            if (buildBranch == null)
            {
                throw new ArgumentNullException(nameof(buildBranch));
            }

            Dialogue branch = new Dialogue
            {
                priority = _current.priority
            };
            buildBranch(new DialogueBuilder(branch, _defaultTitle));
            _current.AddChoiceTargetable(choiceItem, name, description, branch, choiceAction);
            return this;
        }

        public DialogueBuilder CustomChoice(
            GameItem choiceItem,
            Action<DialogueBuilder> buildBranch = null,
            Action choiceAction = null)
        {
            Dialogue branch = null;
            if (buildBranch != null)
            {
                branch = new Dialogue
                {
                    priority = _current.priority
                };
                buildBranch(new DialogueBuilder(branch, _defaultTitle));
            }

            _current.AddCustomChoice(choiceItem, branch, choiceAction);
            return this;
        }

        private Dialogue GetOrCreateNextLine()
        {
            if (!_hasAnyLine)
            {
                _hasAnyLine = true;
                return _current;
            }
            _current = _current.NextDialogue();
            return _current;
        }
    }
}
