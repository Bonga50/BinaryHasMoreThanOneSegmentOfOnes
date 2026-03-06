using System;
using System.Collections.Generic;
using System.Text;

namespace BinaryHasMoreThanOneSegmentOfOnes
{
    public class BinarySegmentSolution
    {
        public bool CheckOnesSegment(string s)
        {
            bool hasOnes = false;
            bool hasOneLocked = false;
            for (int i = 0; i < s.Length; i++) {
                if (s[i] == '1' )
                {
                    if (hasOnes == true && hasOneLocked == true)
                    {
                        return false;
                    }
                    else
                    {
                        hasOnes = true;
                    }
                    
                }
                else
                {
                    hasOneLocked = true;
                }
            }

            return hasOnes;
        }
    }
}
