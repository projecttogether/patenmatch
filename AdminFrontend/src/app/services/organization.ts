import { GeoPosition } from './geo-position';

export interface Organization {
  id: string;
  enabled_newcomer: boolean;
  enabled_locals: boolean;
  name: string;
  email: string;
  website_url: string;
  location: GeoPosition;
  address: string;
  max_distance: number;
  capacity: number;
  target_groups: number[];
  info_text: string;
  logo_url?: string;
}
