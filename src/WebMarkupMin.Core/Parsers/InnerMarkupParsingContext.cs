using System;

using WebMarkupMin.Core.Resources;
using WebMarkupMin.Core.Utilities;

namespace WebMarkupMin.Core.Parsers
{
	/// <summary>
	/// Inner markup parsing context
	/// </summary>
	internal sealed class InnerMarkupParsingContext
	{
		/// <summary>
		/// Source code
		/// </summary>
		private readonly string _sourceCode;

		/// <summary>
		/// Current parsing position
		/// </summary>
		private int _position;

		/// <summary>
		/// Node coordinates
		/// </summary>
		private SourceCodeNodeCoordinates _nodeCoordinates;

		/// <summary>
		/// Offset for peeked character
		/// </summary>
		private int _peekedCharOffset;

		/// <summary>
		/// Saved state of the inner markup parsing context
		/// </summary>
		private InnerMarkupParsingContextState _savedState;

		/// <summary>
		/// Gets a source code
		/// </summary>
		public string SourceCode
		{
			get { return _sourceCode; }
		}

		/// <summary>
		/// Gets a current parsing position
		/// </summary>
		public int Position
		{
			get { return _position; }
		}

		/// <summary>
		/// Gets a length of the source code
		/// </summary>
		public int Length
		{
			get { return _sourceCode.Length; }
		}

		/// <summary>
		/// Gets a length of the source code remainder
		/// </summary>
		public int RemainderLength
		{
			get { return _sourceCode.Length - _position; }
		}

		/// <summary>
		/// Gets a node coordinates
		/// </summary>
		public SourceCodeNodeCoordinates NodeCoordinates
		{
			get { return _nodeCoordinates; }
		}


		/// <summary>
		/// Constructs instance of inner markup parsing context
		/// </summary>
		/// <param name="sourceCode">Source code</param>
		public InnerMarkupParsingContext(string sourceCode)
		{
			_sourceCode = sourceCode;
			_position = 0;
			_nodeCoordinates = new SourceCodeNodeCoordinates(1, 1);
			_peekedCharOffset = 0;
			_savedState = InnerMarkupParsingContextState.Empty;
		}

		/// <summary>
		/// Increases a current parsing position
		/// </summary>
		/// <param name="increment">Increment</param>
		public void IncreasePosition(int increment)
		{
			int oldPosition = _position;
			int newPosition = oldPosition + increment;

			int fragmentStartPosition = oldPosition;
			int fragmentLength = increment;

			int lineCount;
			int charRemainderCount;

			SourceCodeNavigator.CalculateLineCount(_sourceCode, fragmentStartPosition, fragmentLength,
				out lineCount, out charRemainderCount);
			SourceCodeNodeCoordinates currentNodeCoordinates = _nodeCoordinates;

			_nodeCoordinates = SourceCodeNavigator.CalculateAbsoluteNodeCoordinates(currentNodeCoordinates,
				lineCount, charRemainderCount);
			_position = newPosition;
			_peekedCharOffset = 0;
		}

		/// <summary>
		/// Gets a source fragment
		/// </summary>
		/// <returns>Source fragment</returns>
		public string GetSourceFragment()
		{
			return SourceCodeNavigator.GetSourceFragment(_sourceCode, _nodeCoordinates);
		}

		/// <summary>
		/// Returns the current character without changing the current position
		/// </summary>
		/// <returns>Current character</returns>
		public char PeekCurrentChar()
		{
			_peekedCharOffset = 0;

			int currentCharPosition = _position;
			char peekedChar;

			if (currentCharPosition < _sourceCode.Length)
			{
				peekedChar = _sourceCode[currentCharPosition];
			}
			else
			{
				peekedChar = '\0';
			}

			return peekedChar;
		}

		/// <summary>
		/// Returns the next character without changing the current position
		/// </summary>
		/// <returns>Next character</returns>
		public char PeekNextChar()
		{
			_peekedCharOffset++;

			int nextCharPosition = _position + _peekedCharOffset;
			char peekedChar;

			if (nextCharPosition < _sourceCode.Length)
			{
				peekedChar = _sourceCode[nextCharPosition];
			}
			else
			{
				peekedChar = '\0';
			}

			return peekedChar;
		}

		/// <summary>
		/// Saves a state of the inner markup parsing context
		/// </summary>
		public void SaveState()
		{
			_savedState = new InnerMarkupParsingContextState(_position, _nodeCoordinates, _peekedCharOffset);
		}

		/// <summary>
		/// Restores a state of the inner markup parsing context
		/// </summary>
		/// <param name="charOffset">Difference between the current parsing position and the saved one</param>
		/// <exception cref="InvalidOperationException"/>
		public void RestoreSavedState(out int charOffset)
		{
			if (_savedState.IsEmpty)
			{
				throw new InvalidOperationException(
					Strings.ErrorMessage_RestoringInnerMarkupParsingContextStateFailed);
			}

			charOffset = _position - _savedState.Position;

			_position = _savedState.Position;
			_nodeCoordinates = _savedState.NodeCoordinates;
			_peekedCharOffset = _savedState.PeekedCharOffset;

			_savedState = InnerMarkupParsingContextState.Empty;
		}


		/// <summary>
		/// State of the inner markup parsing context
		/// </summary>
		private readonly struct InnerMarkupParsingContextState
		{
			/// <summary>
			/// Gets a current parsing position
			/// </summary>
			public readonly int Position;

			/// <summary>
			/// Gets a node coordinates
			/// </summary>
			public readonly SourceCodeNodeCoordinates NodeCoordinates;

			/// <summary>
			/// Gets a offset for peeked character
			/// </summary>
			public readonly int PeekedCharOffset;

			/// <summary>
			/// Represents a empty state of the inner markup parsing context
			/// </summary>
			public static readonly InnerMarkupParsingContextState Empty = new(-1, SourceCodeNodeCoordinates.Empty, -1);

			/// <summary>
			/// Gets a value indicating whether this state of the inner markup parsing context is empty
			/// </summary>
			public bool IsEmpty
			{
				get { return Position == -1 && NodeCoordinates.IsEmpty && PeekedCharOffset == -1; }
			}


			/// <summary>
			/// Constructs an instance of the inner markup parsing context state
			/// </summary>
			/// <param name="position">Current parsing position</param>
			/// <param name="nodeCoordinates">Node coordinates</param>
			/// <param name="peekedCharOffset">Offset for peeked character</param>
			public InnerMarkupParsingContextState(int position, SourceCodeNodeCoordinates nodeCoordinates, int peekedCharOffset)
			{
				Position = position;
				NodeCoordinates = nodeCoordinates;
				PeekedCharOffset = peekedCharOffset;
			}
		}
	}
}