import { GeoPosition } from './geo-position';

export interface Organization {
  id: string;
  enabled: boolean;
  name: string;
  email: string;
  location: GeoPosition;
  address: string;
  max_distance: number;
  capacity: number;
  target_groups: number[];
}
