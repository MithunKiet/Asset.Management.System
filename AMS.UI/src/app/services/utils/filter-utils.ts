export interface FilterModel {
    [key: string]: {
        filter?: string | boolean | Date | number;
    };
}

export class FilterUtils {
    static buildQueryParams(sort: string, filter: FilterModel, includePagination: boolean = false,
        pageIndex?: number, pageSize?: number): string {
        const params: any = {
            Sort: sort?.trim() || ''
        };

        if (includePagination) {
            params.PageIndex = pageIndex;
            params.PageSize = pageSize;
        }

        const stringFields = [
            'accessory',
            'brand',
            'model',
            'serialNumber',
            'hsnsacCode',
            'vendorName',
            'sapCode',
            'invoiceNumber',
            'remark',
            'departmentName',
            'organization'
        ];

        stringFields.forEach(field => {
            const value = filter?.[field]?.filter;
            if (value !== undefined && value !== null && value !== '') {
                const paramName = field.charAt(0).toUpperCase() + field.slice(1);
                params[paramName] = encodeURIComponent(String(value).trim());
            }
        });

        // Boolean filter
        const isActiveValue = filter?.isActive?.filter;
        if (isActiveValue !== undefined) {
            params.IsActive = encodeURIComponent(String(isActiveValue));
        } else {
            params.IsActive = 'true';
        }

        // Date filters
        const dateFields = ['invoiceDate', 'createdDate'];
        dateFields.forEach(field => {
            const value = filter?.[field]?.filter;
            if (value instanceof Date) {
                params[field.charAt(0).toUpperCase() + field.slice(1)] =
                    encodeURIComponent(value.toISOString().split('T')[0]);
            } else if (value !== undefined && value !== null && String(value).trim()) {
                params[field.charAt(0).toUpperCase() + field.slice(1)] =
                    encodeURIComponent(String(value).trim());
            }
        });

        // Quantity filter - Fixed to use String()
        const quantityValue = filter?.quantity?.filter;
        if (quantityValue !== undefined) {
            params.Quantity = encodeURIComponent(String(quantityValue));
        }

        return Object.entries(params)
            .map(([key, val]) => `${key}=${val}`)
            .join('&');
    }


    static buildQueryParamsFromGrid(
        sort: string,
        filter: FilterModel, // coming from gridApi.getFilterModel()
        includePagination: boolean = false,
        pageIndex?: number,
        pageSize?: number
    ): string {
        const params: Record<string, string> = {
            Sort: sort?.trim() || ''
        };

        if (includePagination) {
            params.PageIndex = pageIndex?.toString() ?? '0';
            params.PageSize = pageSize?.toString() ?? '10';
        }

        for (const field in filter) {
            if (!filter.hasOwnProperty(field)) continue;

            const rawVal = filter[field]?.filter;
            if (rawVal === undefined || rawVal === null || rawVal === '') continue;

            const capitalizedKey = field.charAt(0).toUpperCase() + field.slice(1);

            // Check if it's a date instance (AG Grid may return string or Date based on custom filter logic)
            if (Object.prototype.toString.call(rawVal) === '[object Date]') {
                params[capitalizedKey] = encodeURIComponent((rawVal as Date).toISOString().split('T')[0]);
            } else {
                params[capitalizedKey] = encodeURIComponent(String(rawVal).trim());
            }
        }

        return Object.entries(params)
            .map(([key, value]) => `${key}=${value}`)
            .join('&');
    }

    static buildQueryParamsFromGrid2(
        sort: string,
        filter: any,       // <-- AG Grid dynamic model
        includePagination: boolean = false,
        pageIndex?: number,
        pageSize?: number
    ): string {
        const params: Record<string, string> = {
            Sort: sort?.trim() || ''
        };

        if (includePagination) {
            params.PageIndex = pageIndex?.toString() ?? '1';
            params.PageSize = pageSize?.toString() ?? '10';
        }

        for (const field in filter) {
            if (!filter[field]) continue;

            const fm: any = filter[field]; // <-- IMPORTANT: avoid TS errors
            const key = field.charAt(0).toUpperCase() + field.slice(1);

            // ⭐⭐ Detect AG-Grid Date Filter
            if (fm.dateFrom || fm.dateTo) {

                if (fm.dateFrom) {
                    params[key] = fm.dateFrom;   // <-- PURE STRING, NO CONVERSION
                }

                if (fm.dateTo) {
                    params[key] = fm.dateTo;       // <-- PURE STRING, NO CONVERSION
                }


                continue;
            }

            // ⭐⭐ TEXT / NUMBER
            const rawVal = fm.filter;
            if (rawVal !== null && rawVal !== undefined && rawVal !== '') {
                params[key] = String(rawVal).trim();
            }
        }

        return Object.entries(params)
            .map(([k, v]) => `${k}=${encodeURIComponent(v)}`)
            .join('&');
    }

    static buildQueryString(obj: any): string {
        if (!obj) return '';

        return Object.keys(obj)
            .filter(key => obj[key] !== null && obj[key] !== undefined && obj[key] !== '')
            .map(key => `${encodeURIComponent(key)}=${encodeURIComponent(obj[key])}`)
            .join('&');
    }


}