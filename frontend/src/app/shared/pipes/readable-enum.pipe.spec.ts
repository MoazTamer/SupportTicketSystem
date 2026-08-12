import { ReadableEnumPipe } from './readable-enum.pipe';

describe('ReadableEnumPipe', () => {
  const pipe = new ReadableEnumPipe();

  it('inserts a space before each internal capital letter', () => {
    expect(pipe.transform('InProgress')).toBe('In Progress');
  });

  it('leaves single-word values unchanged', () => {
    expect(pipe.transform('Open')).toBe('Open');
    expect(pipe.transform('Closed')).toBe('Closed');
  });

  it('handles multiple word boundaries', () => {
    expect(pipe.transform('AssigneeChanged')).toBe('Assignee Changed');
  });

  it('returns an empty string for null/undefined/empty input', () => {
    expect(pipe.transform(null)).toBe('');
    expect(pipe.transform(undefined)).toBe('');
    expect(pipe.transform('')).toBe('');
  });
});
