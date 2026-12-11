import { KeywordService } from './keyword.service';
import { LocalStorageService } from './localStorageService';
import { KeywordContext } from './keywordContext';
import { Project } from './project';

describe('KeywordService', () => {
  beforeEach(() => localStorage.removeItem(KeywordContext.appStorageKey));
  afterEach(() => localStorage.removeItem(KeywordContext.appStorageKey));

  it('saves a project and restores it from the existing storage key', () => {
    const service = new KeywordService(new LocalStorageService());
    const project = new Project();
    project.name = 'Example';
    service.saveProject(project);
    expect(localStorage.getItem(KeywordContext.appStorageKey)).not.toBeNull();
    const restored = new KeywordService(new LocalStorageService());
    expect(restored.getProject('example')?.name).toBe('Example');
  });
});
