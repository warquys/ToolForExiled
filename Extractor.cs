using System;
using System.Collections.Generic;
using System.Linq;
using Exiled.API.Features;

namespace ToolForExiled
{
    public class Extractor<TSource>
    {
        public Extractor<TSource> AddSource(IEnumerable<TSource> source)
        {
            if (this.sources == null)
            {
                this.sources = source;
            }
            else if (source != null)
            {
                this.sources = this.sources.Concat(source);
            }
            return this;
        }

        public Extractor<TSource> AddExtraction<TResult>(out QueryResult<TResult> result, TResult @default, bool remove = false)
        {
            Action<TResult> setter;
            result = new QueryResult<TResult>(out setter);
            this.sources = this.GetExtraction<TResult>(this.sources, setter, @default, remove);
            return this;
        }

        public void Execute()
        {
            IEnumerator<TSource> parse = this.sources.GetEnumerator();
            while (parse.MoveNext())
            {
            }
        }

        private IEnumerable<TSource> GetExtraction<TResult>(IEnumerable<TSource> source, Action<TResult> set, TResult @default, bool remove)
        {
            bool isSet = false;
            foreach (TSource item in source)
            {
                try
                {
                    if (!isSet && item is TResult result)
                    {
                        set(result);
                        isSet = true;
                        if (remove)
                        {
                            continue;
                        }
                    }
                }
                catch (Exception e)
                {
                    Log.Error(string.Format("Error when extracting values {0}", e));
                }
                yield return item;
            }
            if (!isSet)
            {
                set(@default);
            }
        }

        private IEnumerable<TSource> sources;
    }
}
