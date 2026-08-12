import { getAvailableStatusTransitions } from './ticket-transitions.util';

describe('getAvailableStatusTransitions', () => {
  it('allows Admin to move Open -> InProgress', () => {
    expect(getAvailableStatusTransitions('Admin', 'Open')).toEqual(['InProgress']);
  });

  it('allows Admin to reopen a Closed ticket', () => {
    expect(getAvailableStatusTransitions('Admin', 'Closed')).toEqual(['Open']);
  });

  it('does NOT allow SupportAgent to reopen a Closed ticket', () => {
    expect(getAvailableStatusTransitions('SupportAgent', 'Closed')).toEqual([]);
  });

  it('allows SupportAgent the normal workflow transitions', () => {
    expect(getAvailableStatusTransitions('SupportAgent', 'InProgress')).toEqual(['Open', 'Resolved']);
  });

  it('only allows Customer to close a Resolved ticket', () => {
    expect(getAvailableStatusTransitions('Customer', 'Resolved')).toEqual(['Closed']);
  });

  it('gives Customer no options on an Open ticket', () => {
    expect(getAvailableStatusTransitions('Customer', 'Open')).toEqual([]);
  });

  it('gives Customer no options on an InProgress ticket', () => {
    expect(getAvailableStatusTransitions('Customer', 'InProgress')).toEqual([]);
  });
});
