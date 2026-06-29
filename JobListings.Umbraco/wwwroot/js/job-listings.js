document.addEventListener('DOMContentLoaded', () => {
    const apiUrl = 'https://localhost:7058/api/jobs';

    const searchBox = document.getElementById('searchBox');
    const locationFilter = document.getElementById('locationFilter');
    const employmentTypeFilter = document.getElementById('employmentTypeFilter');
    const sortBy = document.getElementById('sortBy');
    const btnSearch = document.getElementById('btnSearch');
    const jobListings = document.getElementById('jobListings');

    // Pagination controls
    const jobPagination = document.getElementById('jobPagination');
    const btnPrevPage = document.getElementById('btnPrevPage');
    const btnNextPage = document.getElementById('btnNextPage');
    const pageInfo = document.getElementById('pageInfo');

    let currentPage = 1;
    let currentTotalCount = 0;
    const pageSize = 10;

    // Fetch jobs initially
    fetchJobs();

    // Debounce function
    function debounce(func, delay) {
        let timeoutId;
        return function (...args) {
            clearTimeout(timeoutId);
            timeoutId = setTimeout(() => {
                func.apply(this, args);
            }, delay);
        };
    }

    const debouncedSearch = debounce(() => {
        currentPage = 1;
        fetchJobs();
    }, 300);

    // Event listeners
    btnSearch.addEventListener('click', () => {
        currentPage = 1;
        fetchJobs();
    });

    // Auto-search on input/change
    searchBox.addEventListener('input', debouncedSearch);
    locationFilter.addEventListener('change', debouncedSearch);
    employmentTypeFilter.addEventListener('change', debouncedSearch);
    sortBy.addEventListener('change', debouncedSearch);
    document.getElementById('dateFrom').addEventListener('change', debouncedSearch);
    document.getElementById('dateTo').addEventListener('change', debouncedSearch);

    btnPrevPage.addEventListener('click', () => {
        if (currentPage > 1) {
            currentPage--;
            fetchJobs();
        }
    });

    btnNextPage.addEventListener('click', () => {
        const maxPage = Math.ceil(currentTotalCount / pageSize);
        if (currentPage < maxPage) {
            currentPage++;
            fetchJobs();
        }
    });

    async function fetchJobs() {
        jobListings.innerHTML = '<div class="job-loading">Loading jobs...</div>';

        try {
            const queryParams = new URLSearchParams();
            
            if (searchBox.value) queryParams.append('SearchTerm', searchBox.value);
            if (locationFilter.value) queryParams.append('Location', locationFilter.value);
            if (employmentTypeFilter.value) queryParams.append('EmploymentType', employmentTypeFilter.value);
            if (sortBy.value) queryParams.append('SortBy', sortBy.value);
            
            const dateFrom = document.getElementById('dateFrom').value;
            const dateTo = document.getElementById('dateTo').value;
            
            if (dateFrom) queryParams.append('DateFrom', dateFrom);
            if (dateTo) queryParams.append('DateTo', dateTo);
            
            // Only active by default (handled by DTO initialization, but we can be explicit)
            queryParams.append('IsActive', 'true');
            queryParams.append('PageNumber', currentPage);
            queryParams.append('PageSize', pageSize);

            const url = `${apiUrl}?${queryParams.toString()}`;
            
            const response = await fetch(url);
            
            if (!response.ok) {
                throw new Error(`HTTP error! status: ${response.status}`);
            }
            
            const pagedResult = await response.json();
            currentTotalCount = pagedResult.totalCount || 0;
            renderJobs(pagedResult.items || []);
            updatePaginationUI();
        } catch (error) {
            console.error("Could not fetch jobs:", error);
            jobListings.innerHTML = '<div class="job-error">Failed to load jobs. Please try again later.</div>';
            jobPagination.style.display = 'none';
        }
    }

    function updatePaginationUI() {
        const maxPage = Math.ceil(currentTotalCount / pageSize);
        
        if (maxPage <= 1) {
            jobPagination.style.display = 'none';
        } else {
            jobPagination.style.display = 'block';
            pageInfo.textContent = `Page ${currentPage} of ${maxPage}`;
            
            btnPrevPage.disabled = currentPage === 1;
            btnNextPage.disabled = currentPage >= maxPage;
        }
    }

    function renderJobs(jobs) {
        if (!jobs || jobs.length === 0) {
            jobListings.innerHTML = '<div class="job-empty">No jobs found matching your criteria.</div>';
            return;
        }

        jobListings.innerHTML = '';
        
        jobs.forEach(job => {
            const date = new Date(job.publishedDate).toLocaleDateString('en-US', {
                year: 'numeric', month: 'short', day: 'numeric'
            });

            const card = document.createElement('div');
            card.className = 'job-card';
            
            card.innerHTML = `
                <h3 class="job-title">${escapeHtml(job.title)}</h3>
                <p class="job-desc">${escapeHtml(job.shortDescription)}</p>
                <div class="job-meta">
                    <span class="job-tag">📍 ${escapeHtml(job.location)}</span>
                    <span class="job-tag">💼 ${escapeHtml(job.employmentType)}</span>
                    <span class="job-date">📅 ${date}</span>
                </div>
            `;
            
            jobListings.appendChild(card);
        });
    }

    function escapeHtml(unsafe) {
        if (!unsafe) return '';
        return unsafe
             .replace(/&/g, "&amp;")
             .replace(/</g, "&lt;")
             .replace(/>/g, "&gt;")
             .replace(/"/g, "&quot;")
             .replace(/'/g, "&#039;");
    }
});
